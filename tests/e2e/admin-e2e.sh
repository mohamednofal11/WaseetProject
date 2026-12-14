#!/usr/bin/env bash
B=${BASE:-http://localhost:5199}
W=$(cygpath -m "$(mktemp -d)")
DB="${DB_SERVER:-(localdb)\MSSQLLocalDB}"
pass=0; fail=0
ok(){ echo "PASS  $1"; pass=$((pass+1)); }
ko(){ echo "FAIL  $1"; fail=$((fail+1)); }
dec(){ perl -CS -pe 's/&#x([0-9A-Fa-f]+);/chr(hex($1))/ge'; }
token(){ grep -o 'name="__RequestVerificationToken" type="hidden" value="[^"]*"' | head -1 | sed 's/.*value="//;s/"$//'; }
sql(){ sqlcmd -S "$DB" -d "${DB_NAME:-WaseetClaudeChatTest}" -h -1 -W -Q "set nocount on; $1" | tr -d '\r' | head -1; }
login(){ local t; t=$(curl -s -c "$W/$1" -b "$W/$1" "$B/Account/Login" | token)
  curl -s -o /dev/null -w "%{http_code}" -c "$W/$1" -b "$W/$1" "$B/Account/Login" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Email=$2" --data-urlencode "Password=$3"; }
tok(){ curl -s -b "$W/$1" -c "$W/$1" "$B$2" | token; }
decide(){ # jar id decision reasonfile
  local t; t=$(tok "$1" "/Admin/Listings/$2")
  if [ -n "$4" ]; then
    curl -s -o /dev/null -w "%{http_code}" -b "$W/$1" -c "$W/$1" "$B/Admin/Listings/$2/Decide" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "decision=$3" --data-urlencode "reason@$4"
  else
    curl -s -o /dev/null -w "%{http_code}" -b "$W/$1" -c "$W/$1" "$B/Admin/Listings/$2/Decide" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "decision=$3"
  fi; }
status(){ sql "select Status from Properties where Id=$1"; }

[ "$(login admin "${ADMIN_EMAIL:?set ADMIN_EMAIL}" "${ADMIN_PASSWORD:?set ADMIN_PASSWORD}")" = 302 ] && ok "admin login" || ko "admin login"
RUN=$(( (RANDOM * 32768 + RANDOM) % 89999999 )); t=$(curl -s -c "$W/owner" -b "$W/owner" "$B/Account/Register" | token); R=$(curl -s -o /dev/null -w "%{http_code}" -c "$W/owner" -b "$W/owner" "$B/Account/Register" --data-urlencode "__RequestVerificationToken=$t" --data-urlencode "Role=owner" --data-urlencode "FullName=Admin test owner" --data-urlencode "Phone=015$((10000000+RUN))" --data-urlencode "Email=aowner$RUN@test.local" --data-urlencode "Password=TestPass123" --data-urlencode "ConfirmPassword=TestPass123"); [ "$R" = 302 ] && ok "owner registered" || ko "owner register"
OWNER=$(sql "select Id from Users where Email='aowner$RUN@test.local'")
P=$(sql "insert into Properties(Title,Description,Price,ListingType,Status,SizeM2,IsFeatured,ViewsCount,CreatedAt,PropertyTypeId,AreaId,UserId) output inserted.Id values(N'شقة إدارة $RANDOM',N'وصف قديم',1000000,1,2,100,0,0,getdate(),1,1,$OWNER)")
sql "insert into PropertyImages(Url,IsMain,SortOrder,PropertyId) values('/images/test-$P.jpg',1,0,$P)" >/dev/null
echo "listing=$P"

ET=$(tok owner "/Owner/Edit/$P")
printf "%s" "شقة إدارة معدلة $P" > "$W/title.txt"; printf "%s" "وصف جديد بعد التعديل للتجربة" > "$W/desc.txt"
E=$(curl -s -o /dev/null -w "%{http_code}" -b "$W/owner" -c "$W/owner" "$B/Owner/Edit/$P" --data-urlencode "__RequestVerificationToken=$ET" --data-urlencode "Id=$P" \
  --data-urlencode "Title@$W/title.txt" --data-urlencode "Description@$W/desc.txt" --data-urlencode "ListingType=Sale" --data-urlencode "PropertyTypeId=1" --data-urlencode "AreaId=2" \
  --data-urlencode "Price=1250000" --data-urlencode "SizeM2=110" --data-urlencode "Bedrooms=3" --data-urlencode "Bathrooms=2" --data-urlencode "FinishingType=FullyFinished" --data-urlencode "RentPeriod=Monthly")
[ "$E" = 302 ] && ok "owner edit submitted" || ko "owner edit = $E"
[ "$(status $P)" = 1 ] && ok "edit sent listing back to Pending" || ko "status after edit $(status $P)"
[ "$(sql "select case when PreviousSnapshot like '%1000000%' then 1 else 0 end from Properties where Id=$P")" = 1 ] && ok "snapshot of old version stored" || ko "snapshot missing"
[ "$(sql "select isnull(RentPeriod,0) from Properties where Id=$P")" = 0 ] && ok "sale listing saved without rent period" || ko "rent period kept on sale"

curl -s -b "$W/admin" "$B/Admin/Edits" | grep -q "/Admin/Listings/$P" && ok "edits page links to details" || ko "edits link"
D=$(curl -s -b "$W/admin" -w "\n%{http_code}" "$B/Admin/Listings/$P" | dec)
[ "$(echo "$D" | tail -1)" = 200 ] && ok "details page 200" || ko "details $(echo "$D" | tail -1)"
echo "$D" | grep -q "القيمة القديمة" && echo "$D" | grep -q "1,000,000 جنيه" && echo "$D" | grep -q "1,250,000 جنيه" && ok "diff shows old and new price" || ko "diff price"
echo "$D" | grep -q "وصف قديم" && ok "diff shows old description" || ko "diff description"
echo "$D" | grep -q "openstreetmap.org" && ko "map should be removed" || ok "no map on admin details"
echo "$D" | grep -q "aowner$RUN@test.local" && echo "$D" | grep -q "مالك" && ok "advertiser email + role shown" || ko "advertiser info"
echo "$D" | grep -q "test-$P.jpg" && ok "gallery image shown" || ko "gallery"
echo "$D" | grep -q 'value="Approve"' && echo "$D" | grep -q 'value="Reject"' && ok "pending shows Approve + Reject" || ko "pending buttons"

decide admin $P Approve >/dev/null
[ "$(status $P)" = 2 ] && ok "approve -> Available" || ko "approve status $(status $P)"
[ "$(sql "select count(*) from Properties where Id=$P and PreviousSnapshot is null and AdminDecisionAt is not null")" = 1 ] && ok "approve clears snapshot, stores decision date" || ko "approve fields"
[ "$(sql "select count(*) from Notifications where UserId=$OWNER and Type='edit_approved'")" -ge 1 ] && ok "owner notified of approval" || ko "approve notification"

decide admin $P Suspend >/dev/null
[ "$(status $P)" = 2 ] && ok "suspend without reason refused" || ko "suspend without reason changed status"
printf "%s" "صور غير مطابقة للواقع" > "$W/r1.txt"
decide admin $P Suspend "$W/r1.txt" >/dev/null
[ "$(status $P)" = 8 ] && ok "suspend with reason -> Suspended" || ko "suspend status $(status $P)"
[ "$(sql "select count(*) from Notifications where UserId=$OWNER and Type='listing_suspended'")" -ge 1 ] && ok "owner notified of suspension" || ko "suspend notification"
PUB=$(curl -s -o /dev/null -w "%{http_code}" "$B/Property/Details/$P")
[ "$PUB" != 200 ] && ok "suspended listing hidden from public details ($PUB)" || ko "suspended listing still public"
curl -s "$B/Property" | grep -q "/Property/Details/$P\"" && ko "suspended listing in public search" || ok "suspended listing not in public search"
OI=$(curl -s -b "$W/owner" "$B/Owner" | dec)
echo "$OI" | grep -q "صور غير مطابقة للواقع" && echo "$OI" | grep -q "موقوف" && ok "owner sees موقوف + reason" || ko "owner reason"

decide admin $P Approve >/dev/null
[ "$(status $P)" = 8 ] && ok "invalid transition (approve on suspended) refused" || ko "invalid transition allowed"
decide admin $P Republish >/dev/null
[ "$(status $P)" = 2 ] && ok "republish -> Available" || ko "republish $(status $P)"
[ "$(curl -s -o /dev/null -w "%{http_code}" "$B/Property/Details/$P")" = 200 ] && ok "republished listing public again" || ko "republished not public"

decide admin $P Suspend "$W/r1.txt" >/dev/null
printf "%s" "مخالف لشروط النشر" > "$W/r2.txt"
decide admin $P Reject "$W/r2.txt" >/dev/null
[ "$(status $P)" = 3 ] && ok "suspended -> Rejected with reason" || ko "reject $(status $P)"
[ "$(sql "select count(*) from Properties where Id=$P and AdminReason=N'مخالف لشروط النشر'")" = 1 ] && ok "last admin reason stored" || ko "reason stored"
decide admin $P Approve >/dev/null
[ "$(status $P)" = 2 ] && ok "rejected -> Approve" || ko "rejected approve $(status $P)"

OT=$(tok owner "/Owner")
NA=$(curl -s -o /dev/null -w "%{http_code}" -b "$W/owner" "$B/Admin/Listings/$P/Decide" --data-urlencode "__RequestVerificationToken=$OT" --data-urlencode "decision=Suspend" --data-urlencode "reason=x")
[ "$(status $P)" = 2 ] && ok "non-admin cannot decide ($NA)" || ko "non-admin changed status"
NT=$(curl -s -o /dev/null -w "%{http_code}" -b "$W/admin" "$B/Admin/Listings/$P/Decide" --data-urlencode "decision=Suspend" --data-urlencode "reason=x")
[ "$(status $P)" = 2 ] && ok "decide without antiforgery token refused ($NT)" || ko "no-token decide changed status"

L=$(curl -s -b "$W/admin" "$B/Admin/Listings?status=Available&type=Sale&ptype=1" | dec)
echo "$L" | grep -q "/Admin/Listings/$P" && ok "list filter status+type+ptype finds listing" || ko "list filter"
AREA=$(sql "select Name from Areas where Id=2")
L2=$(curl -s -b "$W/admin" -G "$B/Admin/Listings" --data-urlencode "search@$W/title.txt" | dec)
echo "$L2" | grep -q "/Admin/Listings/$P" && ok "list search by title" || ko "list search"
L3=$(curl -s -b "$W/admin" "$B/Admin/Listings?status=Suspended" | dec)
echo "$L3" | grep -q "/Admin/Listings/$P" && ko "suspended filter wrong" || ok "suspended filter excludes available listing"
curl -s -b "$W/admin" "$B/Admin/Listings" | dec | grep -q "كل العقارات" && ok "sidebar has كل العقارات" || ko "sidebar item"

N=$(sql "insert into Properties(Title,Description,Price,ListingType,Status,SizeM2,IsFeatured,ViewsCount,CreatedAt,PropertyTypeId,AreaId,UserId) output inserted.Id values(N'إعلان جديد $RANDOM',N'وصف',500000,2,1,80,0,0,getdate(),1,1,$OWNER)")
curl -s -b "$W/admin" "$B/reviewprop/propview" | grep -q "/Admin/Listings/$N" && ok "review page links new listing to details" || ko "review link"
RT=$(tok admin "/reviewprop/propview")
curl -s -o /dev/null -b "$W/admin" "$B/reviewprop/rejectorder/$N" --data-urlencode "__RequestVerificationToken=$RT" --data-urlencode "reason="
[ "$(status $N)" = 1 ] && ok "review reject without reason refused" || ko "review reject no reason"
curl -s -o /dev/null -b "$W/admin" "$B/reviewprop/approveorder/$N" --data-urlencode "__RequestVerificationToken=$RT"
[ "$(status $N)" = 2 ] && ok "review approve works" || ko "review approve $(status $N)"

echo "---- $pass passed, $fail failed"
rm -rf "$W"
