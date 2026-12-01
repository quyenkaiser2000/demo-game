# Game Brief: Tiên Lộ Kỳ Duyên

<!-- Unity version, 2026-11-27. The browser one-shot this grew from keeps its own brief at
     prototypes/tien-lo-ky-duyen/brief.md, unchanged. Art target: design/art/art-bible.md. -->

## In your words
Tôi có 1 ý tưởng về 1 con game Tu tiên với các VFX fanstasy. Map đẹp mắt, hão huyền thơ mộng. Hiệu ứng skill cực đẹp, Nhưng tôi chưa biết nên làm 1 game 2.5D hay 1 Game 2D kiểu pixel hoặc 2D Isometric HD.

Answers: "Về hươngs thì tôi muốn nó là 1 game theo motip võ lâm. Mạnh lên dần theo cốt truyện nhiệm vụ và cơ duyên từng ngừơi. Còn lại Bạn tự chọn cho hợp lý với 1 thế gioứi tu tiên nhé"

After play: "Về logic hoạt động thì ổn rồi. bây giờ là bước về đồ hoạ hình ảnh đó. Hiênj tại nhìn nhưu đồ chơi vậy."

After play: "Hiênj tại chắc ta không cần vẽ thiết kế 3D nhân vật và quái đâu. Trước tiên tôi muốn 1 nhân vật dựng lên tạm như game MUCK thôi nhưng hoạt ảnh animation phải phong phú và đpej mắt ngầu lòi cùng các skill độc đáo kèm VFX rầm rộ theo tu i thăng tiến. Gom chung lại thành 1 map lớn như muck luôn"

Answers (2026-11-27): Unity + Mixamo · một đại lục dựng sẵn · 4 cảnh giới, skill tiến hóa.

**Pitch:** Bạn là một tán tu trên một đại lục tu tiên rộng lớn: làm nhiệm vụ cốt truyện, gặp những cơ duyên chỉ riêng mình có, và mỗi lần đột phá từ Luyện Khí lên Trúc Cơ, Kim Đan, Nguyên Anh, mọi chiêu thức lại tiến hóa thành một dạng rầm rộ hơn, cho tới khi trảm Yêu Vương trên đỉnh Vân Phong.

**Genre:** Nhập vai hành động 3D theo motip game võ lâm online (MMORPG chơi một người): action-RPG + MMO.

**Controls:** WASD di chuyển · Shift lướt né (có tàn ảnh) · Space nhảy · chuột trái combo kiếm khí (tự quay về yêu thú gần nhất) · 1–4 pháp thuật · R chiêu đặc trưng của cảnh giới · F ngự kiếm phi hành (từ Trúc Cơ) · E nói chuyện / nhặt / cơ duyên · Q đan dược · B đột phá *(guessed)*

**Question:** Combo và skill tiến hóa theo cảnh giới, với animation thật và VFX rầm rộ, có làm cảm giác "mạnh lên dần" đã tay tới mức muốn tu tiếp không?

**Hooks:** Mỗi cảnh giới mọi skill đổi hình dáng và quy mô, mở thêm một chiêu đặc trưng (ngự kiếm phi hành, Kim Đan bộc phát, Pháp Tướng Thiên Địa). Cộng với cơ duyên từng người theo mệnh số.

**Intent:** payoff builds (you said: "mạnh lên dần", "VFX rầm rộ theo tu vi thăng tiến")

## Look and references
- Look (bản dựng tạm): nhân vật Mixamo low-poly đơn giản, quái dựng bằng khối hình cách điệu low-poly theo đúng silhouette ở art bible §3; môi trường low-poly. **Ánh sáng, màu, sương, bloom và VFX theo art bible ngay từ đầu** (đó là thứ được kiểm chứng ở bản này). Mô hình thật theo art bible thay vào sau, không đổi code.
- References: game MUCK, chỉ lấy **phong cách low-poly đơn giản và bản đồ lớn liền mạch** (không lấy tên, nhân vật, hình ảnh hay UI); motip game võ lâm online (thị trấn, nhiệm vụ NPC, thanh skill). Art target: design/art/art-bible.md (§9 cho VFX: ba nhịp gom, bung, tan).
- View: 3D · Camera: nghiêng khoảng 40° bám theo nhân vật, cuộn chuột để zoom *(provisional)*.

## First minute
Bạn đứng trên trận nhãn ở Thanh Vân Trấn, linh khí lơ lửng quanh người, vài tu sĩ bot đi lại. Lão chưởng quỹ có dấu "!" vàng: bấm E nhận nhiệm vụ dọn yêu hồ ngoài cổng trấn. Chạy ra rừng đào, bấm chuột trái: ba nhát chém nối nhau thành vệt lưỡi liềm; Shift lướt né một cú vồ để lại tàn ảnh; bấm 1, phi kiếm xé qua cả bầy. Yêu thú tan thành linh khí xoáy về người, thanh tu vi đầy và bạn lên Luyện Khí tầng 2 trong một vầng sáng.

## Challenge
Trận chiến thật sự đầu tiên ở khoảng phút 2–3: một bầy yêu hồ cùng một thạch quái *(provisional)*. Chết thì về trận nhãn gần nhất, giữ nguyên tu vi. Vùng càng xa trấn yêu thú càng mạnh; Vân Phong Đỉnh cần ít nhất Kim Đan, hoặc cơ duyên tốt cộng kỹ năng *(provisional)*.

## Core loop
- Nhận nhiệm vụ cốt truyện từ NPC, chạy (hoặc ngự kiếm bay) tới vùng được đánh dấu.
- Trảm yêu thú bằng combo, lướt né và skill để lấy tu vi; khám phá tìm cơ duyên ẩn.
- Đủ tu vi thì độ kiếp đột phá: mọi skill tiến hóa, mở chiêu đặc trưng mới.
- Mạnh hơn thì vào vùng xa hơn; chết thì về trận nhãn thử lại.
- Leads: MMO dẫn thế giới, thị trấn, bot, nhiệm vụ và save; action-RPG dẫn chiến đấu, skill và build.

## Goal & fail state
- Thắng: hoàn thành chuỗi nhiệm vụ và trảm Huyết Lang Yêu Vương trên đỉnh Vân Phong *(provisional)*.
- Thua: hết máu thì về trận nhãn gần nhất; không có game over vĩnh viễn.

## Features
- [ ] Nhân vật Mixamo điều khiển mượt: chạy, nhảy, lướt né có tàn ảnh, combo kiếm 3 đòn (5 đòn ở Kim Đan), trúng đòn, chết, ngồi độ kiếp — animation thật từ Mixamo
- [ ] Một đại lục liền mạch: Thanh Vân Trấn, Đào Hoa Lâm, Phù Thạch Sơn, Vân Phong Đỉnh; trận nhãn ở mỗi vùng
- [ ] 4 cảnh giới (Luyện Khí 1–9, Trúc Cơ, Kim Đan, Nguyên Anh) với cảnh độ kiếp ở mỗi lần đột phá
- [ ] 5 skill tiến hóa theo cảnh giới (bảng trong Your systems), VFX theo art bible và §9
- [ ] 3 chiêu đặc trưng: Ngự kiếm phi hành (Trúc Cơ), Kim Đan bộc phát (Kim Đan), Pháp Tướng Thiên Địa (Nguyên Anh)
- [ ] 3 loại yêu thú và boss Huyết Lang Yêu Vương (low-poly tạm), mạnh dần theo vùng
- [ ] Chuỗi nhiệm vụ cốt truyện, cơ duyên theo mệnh số, tu sĩ bot (thin stand-in), lưu game

## Your systems
- cốt truyện nhiệm vụ · in the slice
- cơ duyên từng người · in the slice
- mạnh lên dần (cảnh giới, tu vi) · in the slice
- skill tiến hóa theo cảnh giới · in the slice
- thế giới võ lâm đông người · thin stand-in *(guessed)*

Skill tiến hóa:

| Skill | Luyện Khí | Trúc Cơ | Kim Đan | Nguyên Anh |
|---|---|---|---|---|
| Kiếm khí (đánh thường) | combo 3 đòn | đòn 3 phóng sóng kiếm | combo 5 đòn kèm phi kiếm | kiếm vực: kiếm tự xoay quanh người |
| Thanh Phong Kiếm | 1 phi kiếm | 3 kiếm xòe | mưa vạn kiếm | cự kiếm từ trời giáng |
| Chưởng Tâm Lôi | sét dây chuyền | lôi chưởng sóng xung kích | lôi trường | thiên lôi bão sét |
| Hỏa Liên | sen lửa nổ | sen nở thành vệt | biển sen đỏ | nghiệp hỏa hồng liên khổng lồ |
| Kim Quang Trận | — | khiên pháp trận | trận phản đòn | pháp tướng kim thân |

## Keep
- logic hoạt động ổn rồi *(you said)* — the browser prototype's quest, cơ duyên, realm and combat rules carry over as the reference behaviour

## Avoid
- nhìn như đồ chơi *(you said)* — the placeholder models are temporary; light, colour, fog and VFX follow the art bible from the start
- Tên, nhân vật, art và UI của các game võ lâm có thật: chỉ lấy motip, không sao chép
- Tên, nhân vật, hình ảnh và UI của MUCK: chỉ lấy phong cách low-poly và bản đồ lớn

## Out of scope
- Mô hình và texture thật theo art bible (design/assets/specs/): add it as a feature
- Nhiều boss, boss nhiều giai đoạn, phó bản: grow it
- Luyện đan, luyện khí, ô trang bị: add it as a feature
- Kinh tế lâu dài cân bằng: grow it
- Online: persistent world: needs a server, so not built; built instead: tu sĩ bot, ghi rõ là bot, và nhân vật lưu tại máy

## Build order
1. Nhân vật Mixamo, camera, chạy / nhảy / lướt né, combo kiếm và một yêu thú để chém: cảm giác chiến đấu trước tiên.
2. Hệ thống skill tiến hóa và VFX: 5 skill ở Luyện Khí, rồi từng cảnh giới.
3. Đại lục 4 vùng, trận nhãn, yêu thú theo vùng, boss.
4. Cảnh giới, độ kiếp, chiêu đặc trưng (ngự kiếm, bộc phát, pháp tướng).
5. Nhiệm vụ, cơ duyên, tu sĩ bot, lưu game (theo quy tắc của bản thử trên trình duyệt).

---
**Kill condition:** nếu sau hai lượt chỉnh mà combo và skill vẫn không "đã", hoặc skill ở cảnh giới cao không thấy khác biệt rõ *(guessed)*.

**Who it's for / what they feel:** người mê tiên hiệp và game võ lâm, muốn cảm giác từ tán tu yếu ớt thành cao thủ bằng con đường của riêng mình *(guessed)*.

**Games you love / don't:** motip game võ lâm online (you said); MUCK, cho phong cách low-poly và bản đồ lớn (you said).
