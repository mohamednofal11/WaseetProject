#!/usr/bin/env bash
B=${BASE:-http://localhost:5199}
W=$(cygpath -m "$(mktemp -d)")
DB="${DB_SERVER:-(localdb)\MSSQLLocalDB}"
pass=0; fail=0
ok(){ echo "PASS  $1"; pass=$((pass+1)); }
ko(){ echo "FAIL  $1"; fail=$((fail+1)); }
dec(){ perl -CS -pe 's/&#x([0-9A-Fa-f]+);/chr(hex($1))/ge; s/&#([0-9]+);/chr($1)/ge'; }
token(){ grep -o 'name="__RequestVerificationToken" type="hidden" value="[^"]*"' | head -1 | sed 's/.*value="//;s/"$//'; }
sql(){ sqlcmd -S "$DB" -d "${DB_NAME:-WaseetClaudeChatTest}" -h -1 -W -Q "set nocount on; $1" | tr -d '\r' | head -1; }
tok(){ curl -s -b "$W/$1" -c "$W/$1" "$B$2" | token; }
login(){ local t; t=$(curl -s -c "$W/$1" -b "$W/$1" "$B/Account/Login" | token)
  curl -s -o /dev/null -w "%{http_code}" -c "$W/$1" -b "$W/$1" "$B/Account/Login" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Email=$2" --data-urlencode "Password=$3"; }
register(){ local t; t=$(curl -s -c "$W/$1" -b "$W/$1" "$B/Account/Register" | token)
  curl -s -o /dev/null -w "%{http_code}" -c "$W/$1" -b "$W/$1" "$B/Account/Register" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Role=$2" --data-urlencode "FullName=$3" --data-urlencode "Phone=$4" --data-urlencode "Email=$5" --data-urlencode "Password=TestPass123" --data-urlencode "ConfirmPassword=TestPass123"; }
u8(){ printf "%s" "$2" > "$W/$1"; }

[ "$(login admin "${ADMIN_EMAIL:?set ADMIN_EMAIL}" "${ADMIN_PASSWORD:?set ADMIN_PASSWORD}")" = 302 ] && ok "admin login" || ko "admin login"
RUN=$(( (RANDOM * 32768 + RANDOM) % 89999999 ))
[ "$(register owner owner "V3 owner" "015$((10000000+RUN))" "v3owner$RUN@test.local")" = 302 ] && ok "owner registered" || ko "owner register"
[ "$(register buyer seeker "V3 buyer" "012$((10000000+RUN))" "v3buyer$RUN@test.local")" = 302 ] && ok "buyer registered" || ko "buyer register"
OWNER=$(sql "select Id from Users where Email='v3owner$RUN@test.local'")
BUYER=$(sql "select Id from Users where Email='v3buyer$RUN@test.local'")
P=$(sql "insert into Properties(Title,Description,Price,ListingType,Status,SizeM2,IsFeatured,ViewsCount,CreatedAt,PropertyTypeId,AreaId,UserId) output inserted.Id values(N'فيلا V3 $RUN',N'وصف',2500000000,1,2,300,0,0,getdate(),1,1,$OWNER)")
R=$(sql "insert into Properties(Title,Description,Price,ListingType,Status,SizeM2,IsFeatured,ViewsCount,CreatedAt,PropertyTypeId,AreaId,UserId) output inserted.Id values(N'شقة بلاغ V3 $RUN',N'وصف',900000,1,2,100,0,0,getdate(),1,1,$OWNER)")
echo "sale=$P reported=$R"

H=$(curl -s "$B/Home/Privacy" | dec)
echo "$H" | grep -q "سياسة الموقع وشروط الاستخدام" && ok "policy title" || ko "policy title"
echo "$H" | grep -q "1.5%" && echo "$H" | grep -q "15,000 جنيه" && ok "policy shows 1.5% and example" || ko "policy rate"
echo "$H" | grep -q 'href="/Contact"' && ok "footer/policy link to contact" || ko "contact link"

D=$(curl -s "$B/Property/Details/$R" | dec)
echo "$D" | grep -qiE "wa\.me|whatsapp|tel:|openstreetmap|d-map" && ko "details still has whatsapp/phone/map" || ok "details has no whatsapp, phone or map"
echo "$D" | grep -q "تواصل مع المعلن بشكل خاص" && ok "details keeps private chat button" || ko "chat button"
A=$(curl -s "$B/Advertiser/Details/$OWNER" | dec)
echo "$A" | grep -qiE "wa\.me|tel:" && ko "advertiser page shows phone" || ok "advertiser page has no phone"

curl -s "$B/Contact" | dec | grep -q 'name="Email"' && ok "guest contact page has email field" || ko "guest contact form"
C=$(curl -s -o /dev/null -w "%{http_code}" "$B/Contact" --data-urlencode "Subject=x" --data-urlencode "Body=y")
[ "$C" = 400 ] && ok "contact without antiforgery rejected" || ko "contact no token = $C"
u8 subj.txt "مشكلة تقنية"; u8 short.txt "قصير"; u8 body.txt "الصفحة مش بتفتح عندي من الموبايل لما أدوس على البحث $RUN"
t=$(tok guest /Contact)
BEFORE=$(sql "select count(*) from ContactMessages")
C=$(curl -s -b "$W/guest" -c "$W/guest" "$B/Contact" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Name=Guest $RUN" --data-urlencode "Email=guest$RUN@test.local" --data-urlencode "Subject@$W/subj.txt" --data-urlencode "Body@$W/short.txt" | dec)
echo "$C" | grep -q "20" && [ "$(sql "select count(*) from ContactMessages")" = "$BEFORE" ] && ok "short body refused" || ko "short body"
C=$(curl -s -o /dev/null -w "%{http_code}" -b "$W/guest" -c "$W/guest" "$B/Contact" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Name=Guest $RUN" --data-urlencode "Email=guest$RUN@test.local" --data-urlencode "Subject@$W/subj.txt" --data-urlencode "Body@$W/body.txt")
[ "$C" = 302 ] && ok "guest message sent" || ko "guest send = $C"
GM=$(sql "select top 1 Id from ContactMessages where Email='guest$RUN@test.local' and UserId is null order by Id desc")
[ -n "$GM" ] && ok "guest message stored without user" || ko "guest row"
[ "$(sql "select count(*) from Notifications where Type='contact_received' and TargetUrl='/Admin/ContactMessages/$GM'")" -ge 1 ] && ok "admins notified" || ko "admin notification"

F=$(curl -s -b "$W/buyer" "$B/Contact" | dec)
echo "$F" | grep -q "v3buyer$RUN@test.local\" readonly" && ! echo "$F" | grep -q 'name="Email"' && ok "signed-in contact form prefilled and read-only" || ko "signed-in prefill"
t=$(tok buyer /Contact)
curl -s -o /dev/null -b "$W/buyer" -c "$W/buyer" "$B/Contact" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Name=Hacker" --data-urlencode "Email=evil@test.local" --data-urlencode "Subject@$W/subj.txt" --data-urlencode "Body@$W/body.txt"
UM=$(sql "select top 1 Id from ContactMessages where UserId=$BUYER order by Id desc")
[ "$(sql "select Email from ContactMessages where Id=$UM")" = "v3buyer$RUN@test.local" ] && ok "signed-in message uses account name/email, not form" || ko "form override"
for i in 2 3 4 5; do curl -s -o /dev/null -b "$W/buyer" -c "$W/buyer" "$B/Contact" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Subject@$W/subj.txt" --data-urlencode "Body@$W/body.txt"; done
[ "$(sql "select count(*) from ContactMessages where UserId=$BUYER")" = 5 ] && ok "5 messages allowed" || ko "count $(sql "select count(*) from ContactMessages where UserId=$BUYER")"
L=$(curl -s -b "$W/buyer" -c "$W/buyer" "$B/Contact" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Subject@$W/subj.txt" --data-urlencode "Body@$W/body.txt" | dec)
echo "$L" | grep -q "رسايل كتير" && [ "$(sql "select count(*) from ContactMessages where UserId=$BUYER")" = 5 ] && ok "6th message in an hour rate limited" || ko "rate limit"

AL=$(curl -s -b "$W/admin" "$B/Admin/ContactMessages?status=new" | dec)
echo "$AL" | grep -q "/Admin/ContactMessages/$UM" && ok "admin inbox lists message" || ko "admin inbox"
curl -s -b "$W/admin" "$B/Admin" | dec | grep -q "رسائل التواصل" && ok "admin sidebar has رسائل التواصل" || ko "sidebar item"
curl -s -b "$W/admin" "$B/Admin/ContactMessages/$UM" | dec | grep -q "الصفحة مش بتفتح" && ok "admin opens message" || ko "open message"
[ "$(curl -s -o /dev/null -w "%{http_code}" -b "$W/buyer" "$B/Admin/ContactMessages")" != 200 ] && ok "non-admin blocked from inbox" || ko "inbox not protected"
t=$(tok admin "/Admin/ContactMessages/$UM")
curl -s -o /dev/null -b "$W/admin" -c "$W/admin" "$B/Admin/ContactMessages/$UM/Resolve" --data-urlencode "__RequestVerificationToken=$t"
[ "$(sql "select Status from ContactMessages where Id=$UM")" = 2 ] && ok "message resolved" || ko "resolve"
[ "$(sql "select count(*) from Notifications where UserId=$BUYER and Type='contact_resolved'")" = 1 ] && ok "sender notified on resolve" || ko "resolve notification"

t=$(tok buyer "/Checkout/$P")
curl -s -o /dev/null -b "$W/buyer" -c "$W/buyer" "$B/Checkout/$P" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "CardName=V3 Buyer" --data-urlencode "CardNumber=4242 4242 4242 4242" --data-urlencode "Expiry=12/30" --data-urlencode "Cvv=123"
[ "$(sql "select count(*) from Payments where PropertyId=$P and Status=2")" = 1 ] && ok "purchase paid" || ko "purchase"
[ "$(sql "select concat(CommissionAmount,'|',NetToAdvertiser) from Payments where PropertyId=$P and Status=2")" = "37500000.00|2462500000.00" ] && ok "commission and net stored on payment" || ko "stored $(sql "select concat(CommissionAmount,'|',NetToAdvertiser) from Payments where PropertyId=$P")"
[ "$(sql "select count(*) from Payments where CardLast4 is not null and len(CardLast4)<>4")" = 0 ] && ok "only last 4 card digits stored" || ko "card digits"

M=$(curl -s -b "$W/owner" "$B/Payments/Mine" | dec)
echo "$M" | grep -q "مدفوعاتي" && echo "$M" | grep -q "2,462,500,000 ج.م" && ok "owner sees net amount" || ko "owner payments"
echo "$M" | grep -qE "عمولة|1.5%|37,500,000|2,500,000,000" && ko "commission or full price shown to owner" || ok "owner page hides commission, rate and full price"
N=$(sql "select count(*) from Notifications where UserId=$OWNER and Type='property_purchased' and Body like N'%2,462,500,000%' and Body not like N'%2,500,000,000%'")
[ "$N" = 1 ] && ok "sale notification shows net only" || ko "sale notification"
for pg in /Purchases "/Checkout/Receipt/$(sql "select Reference from Payments where PropertyId=$P and Status=2")"; do curl -s -b "$W/buyer" "$B$pg" | dec | grep -qE "عمولة|صافي|37,500,000" && ko "buyer page $pg shows commission" || ok "buyer page $pg clean"; done
echo "$M" | grep -q 'title="2,462,500,000 جنيه"' && echo "$M" | grep -qE ">2.4.{1,2}مليار<" && ok "stat card shows compact 2.4 مليار with full tooltip" || ko "compact number"
echo "$M" | grep -q "V3 buyer" && ko "buyer name leaked to seller" || ok "buyer details hidden from seller"
curl -s -b "$W/owner" "$B/Dashboard" | dec | grep -q 'href="/Payments/Mine"' && ok "owner sidebar has مدفوعاتي" || ko "owner menu"
[ "$(curl -s -o /dev/null -w "%{http_code}" -b "$W/buyer" "$B/Payments/Mine")" != 200 ] && ok "seeker blocked from مدفوعاتي" || ko "seeker allowed"

AP=$(curl -s -b "$W/admin" "$B/Admin/Payments" | dec)
echo "$AP" | grep -q "صافي ربح وسيط (1.5%)" && echo "$AP" | grep -q "صافي للمعلن" && echo "$AP" | grep -q "37,500,000 ج.م" && ok "admin payments commission columns" || ko "admin columns"
echo "$AP" | grep -q "صافي أرباح وسيط" && ok "admin payments profit card" || ko "admin profit card"
curl -s -b "$W/admin" "$B/Admin" | dec | grep -q "صافي أرباح وسيط" && ok "dashboard profit card" || ko "dashboard card"

u8 reason.txt "معلومات أو سعر غير صحيح"; u8 det.txt "السعر مش حقيقي $RUN"
t=$(curl -s -b "$W/buyer" -c "$W/buyer" "$B/Property/Details/$R" | token)
curl -s -o /dev/null -b "$W/buyer" -c "$W/buyer" "$B/Reports/Create" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "PropertyId=$R" --data-urlencode "Reason@$W/reason.txt" --data-urlencode "Details@$W/det.txt"
REP=$(sql "select top 1 Id from Reports where PropertyId=$R order by Id desc")
[ -n "$REP" ] && ok "report created" || ko "report"
RP=$(curl -s -b "$W/admin" "$B/Admin/Reports" | dec)
echo "$RP" | grep -q "data-reason-default=\"بلاغ: معلومات أو سعر غير صحيح - السعر مش حقيقي $RUN\"" && ok "suspend button with prefilled reason" || ko "suspend button"
echo "$RP" | grep -q "/Admin/Listings/$R" && ok "report links to listing details" || ko "details link"
t=$(tok admin /Admin/Reports)
u8 sreason.txt "إيقاف بسبب بلاغ $RUN"
curl -s -o /dev/null -b "$W/admin" -c "$W/admin" "$B/Admin/SuspendReportedListing" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "id=$REP" --data-urlencode "reason@$W/sreason.txt" --data-urlencode "returnUrl=/Admin/Reports"
[ "$(sql "select Status from Properties where Id=$R")" = 8 ] && ok "listing suspended from report" || ko "suspend status"
[ "$(sql "select case when AdminReason like N'% $RUN' and unicode(AdminReason)=1573 then 1 else 0 end from Properties where Id=$R")" = 1 ] && ok "edited reason saved" || ko "reason"
[ "$(sql "select Status from Reports where Id=$REP")" = 2 ] && ok "report resolved" || ko "report status"
[ "$(sql "select count(*) from Notifications where UserId=$OWNER and Type='listing_suspended'")" -ge 1 ] && ok "advertiser notified" || ko "owner notif"
[ "$(sql "select count(*) from Notifications where UserId=$BUYER and Type='report_resolved'")" -ge 1 ] && ok "reporter notified" || ko "reporter notif"
RP=$(curl -s -b "$W/admin" "$B/Admin/Reports" | dec | perl -0ne "print \$1 if /(<tr>(?:(?!<\/tr>).)*?\/Admin\/Listings\/$R\".*?<\/tr>)/s")
echo "$RP" | grep -q "الإعلان موقوف" && ! echo "$RP" | grep -q "SuspendReportedListing" && ok "suspended listing shows label, no button" || ko "suspended row"

echo "---- $pass passed, $fail failed"
[ "$fail" = 0 ]
