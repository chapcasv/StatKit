# STAT PIPELINE (UI Stats) — Spec v1

Tài liệu mô tả luồng tính stat để hiển thị UI trên client.
Combat là server-authoritative nên pipeline UI không cần deterministic tuyệt đối, nhưng phải rõ ràng, dễ debug, và dùng chung data format.

## 1) Bộ stat v1
Stat cơ bản (raw, int):
- Health
- Agi
- NormalAttack
- CritChance (điểm)

Derived (hiển thị, float):
- CritRate (tỉ lệ crit thật, 0..1 hoặc %)

## 2) Vai trò của StatRules
Mỗi stat có 1 rule thống nhất:
- statType (enum)
- useCurve (bool)
- halfPoint (int)
- cap (int bps 0..10000)

Quy ước:
- useCurve=false => không convert, không có rate.
- useCurve=true => convert theo curve:
  rate = value / (value + halfPoint)
- halfPoint là “điểm để đạt 50%”:
  value = halfPoint => rate = 0.5
- cap:
  - cap=0 => không cap
  - cap>0 => rate bị giới hạn tối đa:
    rate = min(rate, cap/10000)

## 3) Luồng tính stat UI (khuyến nghị)
(1) Thu thập nguồn stat (sources)
- Base stats (tuỳ project)
- Equip stats
- Buff/debuff stats
- Collection/bonus stats
- Clan bonus stats
=> cộng dồn ra 4 stat raw (int)

(2) Tính derived UI values (nếu rule bật useCurve)
Ví dụ cho CritChance:
- rawCrit = CritChance (điểm)
- if useCurve:
  critRate = rawCrit / (rawCrit + halfPoint)
  if cap>0: critRate = min(critRate, cap/10000)
  critRatePercent = critRate * 100

(3) Hiển thị UI
- Hiển thị raw (điểm) + derived (%)
- Ví dụ:
  CritChance: 1500 điểm
  CritRate: 30.0%

## 4) Ghi chú quan trọng
- Vì client chỉ hiển thị UI, phép chia có thể dùng float.
- Combat server vẫn là chân lý cuối cùng.
- Nên giữ pipeline rõ để giảm sai lệch UI và dễ debug.
