#!/usr/bin/env bash
B=${BASE:-http://localhost:5199}
W=$(cygpath -m "$(mktemp -d)")
DB="${DB_SERVER:-(localdb)\MSSQLLocalDB}"
pass=0; fail=0
ok(){ echo "PASS  $1"; pass=$((pass+1)); }
ko(){ echo "FAIL  $1"; fail=$((fail+1)); }
dec(){ perl -CS -pe 's/&#x([0-9A-Fa-f]+);/chr(hex($1))/ge'; }
token(){ grep -o 'name="__RequestVerificationToken" type="hidden" value="[^"]*"' | head -1 | sed 's/.*value="//;s/"$//'; }
register(){ # jar email role phone
  local t; t=$(curl -s -c "$W/$1" -b "$W/$1" "$B/Account/Register" | token)
  curl -s -o /dev/null -w "%{http_code}" -c "$W/$1" -b "$W/$1" "$B/Account/Register" \
    --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Role=$3" --data-urlencode "FullName=Test $3" \
    --data-urlencode "Phone=$4" --data-urlencode "Email=$2" --data-urlencode "Password=TestPass123" --data-urlencode "ConfirmPassword=TestPass123"
}
sql(){ sqlcmd -S "$DB" -d "${DB_NAME:-WaseetClaudeChatTest}" -h -1 -W -Q "set nocount on; $1" | tr -d '\r' | head -1; }

RUN=$(( (RANDOM * 32768 + RANDOM) % 89999999 ))
printf "%s" "السلام عليكم، الشقة متاحة؟ كلمني 01012345678 أو test@mail.com" > "$W/m1.txt"
printf "%s" "أيوه متاحة، تحب تعاين امتى؟" > "$W/m2.txt"
[ "$(register owner "owner$RUN@test.local" owner 010$((10000000+RUN)))" = 302 ] && ok "owner registered" || ko "owner register"
[ "$(register seeker "seeker$RUN@test.local" seeker 011$((10000000+RUN)))" = 302 ] && ok "seeker registered" || ko "seeker register"
[ "$(register other "other$RUN@test.local" seeker 012$((10000000+RUN)))" = 302 ] && ok "third user registered" || ko "third user register"

OWNER=$(sql "select Id from Users where Email='owner$RUN@test.local'")
PID=$(sql "insert into Properties(Title,Description,Price,ListingType,Status,SizeM2,IsFeatured,ViewsCount,CreatedAt,PropertyTypeId,AreaId,UserId) output inserted.Id values(N'شقة اختبار $RUN',N'وصف',1500000,1,2,120,0,0,getdate(),1,1,$OWNER)")
echo "owner=$OWNER property=$PID"

DET=$(curl -s -b "$W/seeker" "$B/Property/Details/$PID")
echo "$DET" | grep -q "/Chat/Start/$PID" && ok "details page has chat button for seeker" || ko "details page chat button"
echo "$DET" | grep -q "action=\"/Chat/Start/$PID\"" && ok "details message box posts to private chat" || ko "details message box does not post to chat"
echo "$DET" | grep -q "/Inquiries/Send" && ko "details page still posts to old /Inquiries/Send" || ok "no old /Inquiries/Send form on details page"

START=$(curl -s -b "$W/seeker" -c "$W/seeker" -w "\n%{http_code}" "$B/Chat/Start/$PID")
[ "$(echo "$START" | tail -1)" = 200 ] && ok "GET /Chat/Start/$PID = 200" || ko "GET /Chat/Start = $(echo "$START" | tail -1)"
T=$(echo "$START" | token)
echo "$START" | grep -q 'js/pages/chat.js' && ok "chat.js referenced" || ko "chat.js not referenced"

LOC=$(curl -s -o /dev/null -w "%{http_code} %{redirect_url}" -b "$W/seeker" -c "$W/seeker" "$B/Chat/Start/$PID" \
  --data-urlencode "__RequestVerificationToken=$T" --data-urlencode "Body@$W/m1.txt")
echo "start POST -> $LOC"
CID=$(echo "$LOC" | grep -o '/Chat/[0-9]*' | grep -o '[0-9]*$')
[ -n "$CID" ] && ok "conversation created (id $CID)" || ko "conversation not created"

ROW=$(sql "select count(*) from Inquiries where Id=0$CID and IsChat=1 and PropertyId=$PID and ReceiverId=$OWNER")
[ "$ROW" = 1 ] && ok "inquiry row is (property, seeker -> owner)" || ko "inquiry row"
SAVED=$(sql "select Body from InquiryMessages where InquiryId=0$CID")
ARAB=$(sql "select count(*) from InquiryMessages where InquiryId=0$CID and unicode(substring(Body,1,1)) between 1536 and 1791")
[ "$ARAB" = 1 ] && ok "Arabic text stored correctly" || ko "Arabic text stored as ?"
echo "$SAVED" | grep -q "01012345678\|test@mail.com" && ko "contact details NOT masked" || ok "contact details masked in saved message"

OLIST=$(curl -s -b "$W/owner" "$B/Chat" | dec)
echo "$OLIST" | grep -q "/Chat/$CID" && ok "owner sees conversation in /Chat" || ko "owner /Chat list"
echo "$OLIST" | grep -q "مهتم بالعقار" && ok "owner sees label مهتم بالعقار" || ko "owner label"
echo "$OLIST" | grep -q "seeker$RUN@test.local\|011$((10000000+RUN))" && ko "seeker personal data leaked to owner" || ok "no seeker personal data on owner list"
NOTE=$(sql "select count(*) from Notifications where UserId=$OWNER and Type='chat_message' and IsRead=0")
[ "$NOTE" -ge 1 ] 2>/dev/null && ok "owner got chat notification ($NOTE unread)" || ko "owner notification ($NOTE)"

OCONV=$(curl -s -b "$W/owner" -c "$W/owner" -w "\n%{http_code}" "$B/Chat/$CID")
[ "$(echo "$OCONV" | tail -1)" = 200 ] && ok "owner opens /Chat/$CID" || ko "owner open conversation $(echo "$OCONV" | tail -1)"
OT=$(echo "$OCONV" | token)
LAST=$(sql "select max(Id) from InquiryMessages where InquiryId=$CID")

REPLY=$(curl -s -w "\n%{http_code}" -b "$W/owner" -c "$W/owner" "$B/Chat/$CID/Send" -H "Accept: application/json" -H "RequestVerificationToken: $OT" \
  -H "X-Requested-With: XMLHttpRequest" --data-urlencode "Body@$W/m2.txt")
echo "reply -> $(echo "$REPLY" | head -1)"
[ "$(echo "$REPLY" | tail -1)" = 200 ] && echo "$REPLY" | grep -q '"ok":true' && ok "owner reply via AJAX JSON" || ko "owner reply via AJAX"

POLL=$(curl -s -w "\n%{http_code}" -b "$W/seeker" -H "Accept: application/json" "$B/Chat/$CID/Messages?after=$LAST")
echo "seeker poll -> $(echo "$POLL" | head -1)"
echo "$POLL" | head -1 | grep -q '"mine":false' && ok "seeker poll returns owner reply" || ko "seeker poll"
SEEKER=$(sql "select Id from Users where Email='seeker$RUN@test.local'")
SN=$(sql "select count(*) from Notifications where UserId=$SEEKER and Type='chat_message'")
[ "$SN" -ge 1 ] 2>/dev/null && ok "seeker got reply notification" || ko "seeker notification"

SCONV=$(curl -s -b "$W/seeker" "$B/Chat/$CID" | dec)
echo "$SCONV" | grep -q "صاحب العقار" && ok "seeker sees label صاحب العقار" || ko "seeker label"
echo "$SCONV" | grep -q "owner$RUN@test.local\|010$((10000000+RUN))" && ko "owner personal data leaked to seeker" || ok "no owner personal data on seeker page"

C3=$(curl -s -o /dev/null -w "%{http_code}" -b "$W/other" "$B/Chat/$CID")
[ "$C3" = 404 ] && ok "non-participant gets 404" || ko "non-participant got $C3"
M3=$(curl -s -o /dev/null -w "%{http_code}" -b "$W/other" -H "Accept: application/json" "$B/Chat/$CID/Messages?after=0")
[ "$M3" = 404 ] && ok "non-participant poll 404" || ko "non-participant poll $M3"
NT=$(curl -s -o /dev/null -w "%{http_code}" -b "$W/seeker" -H "Accept: application/json" "$B/Chat/$CID/Send" --data-urlencode "Body=x")
[ "$NT" = 400 ] && ok "send without antiforgery token rejected" || ko "no-token send got $NT"

echo "---- $pass passed, $fail failed"
echo "PROPERTY=$PID CHAT=$CID RUN=$RUN"
rm -rf "$W"
