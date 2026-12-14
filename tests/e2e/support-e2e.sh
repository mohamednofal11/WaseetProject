#!/usr/bin/env bash
B=${BASE:-http://localhost:5199}
W=$(cygpath -m "$(mktemp -d)")
DB="${DB_SERVER:-(localdb)\MSSQLLocalDB}"
pass=0; fail=0
ok(){ echo "PASS  $1"; pass=$((pass+1)); }
ko(){ echo "FAIL  $1"; fail=$((fail+1)); }
dec(){ perl -CS -pe 's/&#x([0-9A-Fa-f]+);/chr(hex($1))/ge; s/&#([0-9]+);/chr($1)/ge; s/\\u([0-9A-Fa-f]{4})/chr(hex($1))/ge'; }
token(){ grep -o 'name="__RequestVerificationToken" type="hidden" value="[^"]*"' | head -1 | sed 's/.*value="//;s/"$//'; }
sql(){ sqlcmd -S "$DB" -d "${DB_NAME:-WaseetClaudeChatTest}" -h -1 -W -Q "set nocount on; $1" | tr -d '\r' | head -1; }
tok(){ curl -s -b "$W/$1" -c "$W/$1" "$B$2" | token; }
login(){ local t; t=$(curl -s -c "$W/$1" -b "$W/$1" "$B/Account/Login" | token)
  curl -s -o /dev/null -w "%{http_code}" -c "$W/$1" -b "$W/$1" "$B/Account/Login" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Email=$2" --data-urlencode "Password=$3"; }
register(){ local t; t=$(curl -s -c "$W/$1" -b "$W/$1" "$B/Account/Register" | token)
  curl -s -o /dev/null -w "%{http_code}" -c "$W/$1" -b "$W/$1" "$B/Account/Register" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Role=$2" --data-urlencode "FullName=$3" --data-urlencode "Phone=$4" --data-urlencode "Email=$5" --data-urlencode "Password=TestPass123" --data-urlencode "ConfirmPassword=TestPass123"; }
u8(){ printf "%s" "$2" > "$W/$1"; }
post(){ local t; t=$(tok "$1" "$2"); curl -s -o /dev/null -w "%{http_code}" -b "$W/$1" -c "$W/$1" "$B$3" --data-urlencode "__RequestVerificationToken=$t" "${@:4}"; }
reply(){ local t; t=$(tok "$1" "$2"); curl -s -b "$W/$1" -c "$W/$1" -H "Accept: application/json" -H "RequestVerificationToken: $t" "$B$3" --data-urlencode "Body@$4"; }

[ "$(login admin "${ADMIN_EMAIL:?set ADMIN_EMAIL}" "${ADMIN_PASSWORD:?set ADMIN_PASSWORD}")" = 302 ] && ok "admin login" || ko "admin login"
RUN=$(( (RANDOM * 32768 + RANDOM) % 89999999 ))
[ "$(register owner owner "Support owner" "015$((10000000+RUN))" "sowner$RUN@test.local")" = 302 ] && ok "owner registered" || ko "owner register"
[ "$(register other seeker "Support other" "012$((10000000+RUN))" "sother$RUN@test.local")" = 302 ] && ok "other user registered" || ko "other register"
OWNER=$(sql "select Id from Users where Email='sowner$RUN@test.local'")
u8 subj.txt "استفسار عن الدفع"; u8 body.txt "عندي سؤال عن طريقة استلام فلوس البيع على وسيط $RUN"
u8 a1.txt "أهلًا، الفلوس بتتحول خلال يومين عمل."; u8 o1.txt "تمام شكرًا، وهل في رسوم على التحويل؟"; u8 late.txt "رسالة بعد القفل"
[ "$(post owner /Contact /Contact --data-urlencode "Subject@$W/subj.txt" --data-urlencode "Body@$W/body.txt")" = 302 ] && ok "owner sent contact message" || ko "owner contact"
ID=$(sql "select top 1 Id from ContactMessages where UserId=$OWNER order by Id desc"); echo "message=$ID"

curl -s -b "$W/owner" "$B/Dashboard" | dec | grep -q 'href="/Support"' && ok "sidebar has رسائلي للدعم" || ko "sidebar link"
curl -s -b "$W/owner" "$B/Support" | grep -q "/Support/$ID" && ok "owner support list shows message" || ko "support list"
[ "$(curl -s -o /dev/null -w "%{http_code}" -b "$W/other" "$B/Support/$ID")" = 404 ] && ok "other user gets 404 on conversation" || ko "other user can read"
[ "$(curl -s -o /dev/null -w "%{http_code}" -b "$W/other" "$B/Support/$ID/Messages?after=0")" = 404 ] && ok "other user gets 404 on polling" || ko "other user can poll"
R=$(reply other /Support "/Support/$ID/Send" "$W/o1.txt"); echo "$R" | grep -q '"ok":false' && [ "$(sql "select count(*) from ContactReplies where ContactMessageId=$ID")" = 0 ] && ok "other user cannot post" || ko "other user posted: $R"
[ "$(curl -s -o /dev/null -w "%{http_code}" -b "$W/owner" "$B/Support/$ID/Send" --data-urlencode "Body=x")" = 400 ] && ok "reply without antiforgery rejected" || ko "antiforgery"

A=$(curl -s -b "$W/admin" "$B/Admin/ContactMessages/$ID" | dec)
echo "$A" | grep -q "المحادثة مع المرسل" && echo "$A" | grep -q 'id="chat-form"' && ok "admin page has chat box" || ko "admin chat box"
R=$(reply admin "/Admin/ContactMessages/$ID" "/Admin/ContactMessages/$ID/Reply" "$W/a1.txt"); echo "$R" | grep -q '"ok":true' && ok "admin reply sent" || ko "admin reply: $R"
[ "$(sql "select Status from ContactMessages where Id=$ID")" = 3 ] && ok "first admin reply sets InProgress" || ko "status after admin reply"
[ "$(sql "select count(*) from Notifications where UserId=$OWNER and Type='support_reply' and TargetUrl='/Support/$ID'")" = 1 ] && ok "owner notified of admin reply" || ko "owner notif"
P=$(curl -s -b "$W/owner" "$B/Support/$ID/Messages?after=0" | dec)
echo "$P" | grep -q "يومين عمل" && echo "$P" | grep -q '"closed":false' && echo "$P" | grep -q 'فريق وسيط' && ok "owner polling gets admin reply" || ko "owner poll: $P"
R=$(reply owner "/Support/$ID" "/Support/$ID/Send" "$W/o1.txt"); echo "$R" | grep -q '"ok":true' && ok "owner reply sent" || ko "owner reply: $R"
[ "$(sql "select count(*) from Notifications where Type='support_reply' and TargetUrl='/Admin/ContactMessages/$ID'")" -ge 1 ] && ok "admins notified of owner reply" || ko "admin notif"
curl -s -b "$W/admin" "$B/Admin/ContactMessages?status=progress" | dec | grep -q "1 رد جديد" && ok "admin list shows unread reply count + قيد المتابعة filter" || ko "unread count"
curl -s -b "$W/admin" "$B/Admin/ContactMessages/$ID/Messages?after=0" | dec | grep -q "رسوم على التحويل" && ok "admin polling gets owner reply" || ko "admin poll"
[ "$(sql "select count(*) from ContactReplies where ContactMessageId=$ID and IsFromAdmin=0 and ReadAt is null")" = 0 ] && ok "admin view marks user replies read" || ko "read marking"

[ "$(post admin "/Admin/ContactMessages/$ID" "/Admin/ContactMessages/$ID/Resolve" --data-urlencode "returnUrl=/Admin/ContactMessages/$ID")" = 302 ] && ok "admin resolved" || ko "resolve"
[ "$(sql "select concat(Status,'|',case when ResolvedByUserId is null then 0 else 1 end) from ContactMessages where Id=$ID")" = "2|1" ] && ok "status Resolved with ResolvedByUserId" || ko "resolved fields"
[ "$(sql "select count(*) from Notifications where UserId=$OWNER and Type='contact_resolved' and TargetUrl='/Support/$ID'")" = 1 ] && ok "owner notified of resolve" || ko "resolve notif"
curl -s -b "$W/owner" "$B/Support/$ID/Messages?after=999999" | grep -q '"closed":true' && ok "polling reports closed" || ko "poll closed"
O=$(curl -s -b "$W/owner" "$B/Support/$ID" | dec)
echo "$O" | grep -q 'id="chat-form"[^>]*hidden' && echo "$O" | grep -q "تم حل المشكلة" && ! echo "$O" | grep -q 'id="chat-closed"[^>]*hidden' && ok "owner sees closed read-only chat" || ko "owner closed view"
A=$(curl -s -b "$W/admin" "$B/Admin/ContactMessages/$ID" | dec)
echo "$A" | grep -q 'id="chat-form"[^>]*hidden' && echo "$A" | grep -q "إعادة فتح" && ok "admin sees closed chat + reopen" || ko "admin closed view"
R=$(reply owner "/Support/$ID" "/Support/$ID/Send" "$W/late.txt"); echo "$R" | grep -q '"ok":false' && ok "server refuses owner post on resolved" || ko "owner posted after close"
R=$(reply admin "/Admin/ContactMessages/$ID" "/Admin/ContactMessages/$ID/Reply" "$W/late.txt"); echo "$R" | grep -q '"ok":false' && ok "server refuses admin post on resolved" || ko "admin posted after close"
[ "$(sql "select count(*) from ContactReplies where ContactMessageId=$ID")" = 2 ] && ok "no replies stored after close" || ko "reply count"

[ "$(post admin "/Admin/ContactMessages/$ID" "/Admin/ContactMessages/$ID/Reopen")" = 302 ] && [ "$(sql "select Status from ContactMessages where Id=$ID")" = 3 ] && ok "admin reopened" || ko "reopen"
R=$(reply owner "/Support/$ID" "/Support/$ID/Send" "$W/o1.txt"); echo "$R" | grep -q '"ok":true' && ok "owner can reply after reopen" || ko "reply after reopen"

u8 gsubj.txt "اقتراح"; u8 gbody.txt "اقتراح من زائر بدون حساب عن الموقع $RUN"
post guest /Contact /Contact --data-urlencode "Name=Guest $RUN" --data-urlencode "Email=sguest$RUN@test.local" --data-urlencode "Subject@$W/gsubj.txt" --data-urlencode "Body@$W/gbody.txt" >/dev/null
G=$(sql "select top 1 Id from ContactMessages where Email='sguest$RUN@test.local'")
A=$(curl -s -b "$W/admin" "$B/Admin/ContactMessages/$G" | dec)
echo "$A" | grep -q "المرسل زائر بدون حساب" && ! echo "$A" | grep -q 'id="chat-form"' && ok "guest message: no chat box, email note" || ko "guest view"
R=$(reply admin "/Admin/ContactMessages/$G" "/Admin/ContactMessages/$G/Reply" "$W/a1.txt"); echo "$R" | grep -q '"ok":false' && ok "server refuses reply to guest" || ko "replied to guest"
[ "$(curl -s -o /dev/null -w "%{http_code}" -b "$W/owner" "$B/Admin/ContactMessages/$ID/Messages?after=0")" != 200 ] && ok "non-admin blocked from admin poll" || ko "admin poll open"

echo "---- $pass passed, $fail failed"
[ "$fail" = 0 ]
