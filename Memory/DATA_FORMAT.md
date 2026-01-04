# DATA FORMAT (JSON) — Spec v1 (tương thích DataHolder)

## 0) Quy ước DataHolder bắt buộc
- File nằm trong: `Resources/Data/`
- Tên file = `TypeName` (ví dụ `StatRules.txt`)
- Nội dung file là JSON MẢNG `T[]` (vì DataHolder deserialize T[])

Trong v1:
- `StatRules.txt` là mảng có 1 phần tử (global config, id=0).

## 1) StatRules.txt (global config)

### Schema
`StatRules` (object, nằm trong mảng):
- `id` (int) — global config dùng id=0
- `rules` (array) — mỗi phần tử là `StatRule`

`StatRule`:
- `statType` (int) — enum value của StatType (JSON lưu số)
- `useCurve` (bool)
- `halfPoint` (int) — điểm để đạt 50% (chỉ có ý nghĩa khi useCurve=true)
- `cap` (int) — bps (0..10000)
  - cap=0 => không cap
  - cap=8000 => cap 80.00%

### Ví dụ file (4 stat)
Lưu ý: `statType` là số (enum index). Ví dụ dưới đây giả định:
- Health=0, Agi=1, NormalAttack=2, CritChance=3

```json
[
  {
    "id": 0,
    "rules": [
      { "statType": 0, "useCurve": false, "halfPoint": 0,   "cap": 0 },
      { "statType": 1, "useCurve": false, "halfPoint": 0,   "cap": 0 },
      { "statType": 2, "useCurve": false, "halfPoint": 0,   "cap": 0 },

      { "statType": 3, "useCurve": true,  "halfPoint": 450, "cap": 0 }
    ]
  }
]
Nếu useCurve=true, rate = value / (value + halfPoint)

Khi value = halfPoint => rate = 50%

Ví dụ: muốn 300 điểm = 40%:
K = 300 * (1-0.4)/0.4 = 450
=> halfPoint = 450

Lưu ý cho AI khi sinh data

Xuất strict JSON (không comment).

StatRules.txt phải là mảng.

statType lưu dạng số theo enum.

Với stat không cần curve/cap:

useCurve=false, halfPoint=0, cap=0

Nếu có cap:

cap theo bps 0..10000 (vd 8000 = 80.00%).