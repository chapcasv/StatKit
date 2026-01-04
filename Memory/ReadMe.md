# Stat Package (UI Stats) + Server-Authoritative Combat — Spec v1

## Mục tiêu
- Combat chạy 100% trên server (server-authoritative).
- Client tính stat chỉ để hiển thị UI cho người chơi, không quyết định kết quả combat.
- Data ở dạng text (JSON) và tương thích cơ chế load/save của DataHolder (Resources/Data/<TypeName>.txt).

## Phạm vi v1
Bộ stat tối thiểu:
- Health (int)
- Agi (int)
- NormalAttack (int)
- CritChance (int, là “điểm crit”, KHÔNG phải %)

Derived UI value:
- CritRate (%) được tính runtime bằng curve diminishing return (nếu bật useCurve).

## StatRules là gì?
`StatRules` là config toàn cục (global config) dùng để mô tả:
- Stat nào cần convert “điểm -> tỉ lệ” bằng curve (diminishing return)
- Tham số curve `halfPoint`
- Cap cho tỉ lệ (nếu cần)

## Quy ước quan trọng
- `StatType` là enum (JSON lưu dạng số, không dùng string).
- `useCurve = false` => không convert, UI chỉ hiển thị raw value.
- `useCurve = true` => dùng công thức:
  rate = value / (value + halfPoint)
- `halfPoint` có ý nghĩa: số điểm để đạt 50% (value = halfPoint => rate = 0.5)
- `cap` (bps 0..10000):
  - cap = 0 => không cap
  - cap = 8000 => cap 80.00%

## Tích hợp với DataHolder (tóm tắt)
- DataHolder load theo `Resources/Data/<TypeName>.txt`.
- JSON phải là MẢNG `T[]`.
- Vì vậy:
  - File phải tên: `StatRules.txt`
  - Nằm trong: `Assets/**/Resources/Data/StatRules.txt`
  - Nội dung là mảng, thường 1 phần tử (id=0)

## Deliverables
- Data:
  - `StatRules.txt` (global config)
- Runtime:
  - API đọc StatRules từ DataHolder và cung cấp hàm convert cho UI (vd CritChance -> CritRate%).
- Editor:
  - Tab editor theo BaseTab/CardTab pattern để chỉnh StatRules và Save bằng DataHolder.
