# Đánh nhau bằng xúc xắc ngầm, trừ chỉ số theo cặp, đòn tâm linh: Kế hoạch thực hiện

> **Dành cho agent thực hiện:** BẮT BUỘC dùng skill superpowers:subagent-driven-development (khuyên dùng) hoặc superpowers:executing-plans để làm theo từng task. Các bước dùng checkbox (`- [ ]`) để theo dõi.

**Mục tiêu:** Mọi đòn đánh là một lần đọ xúc xắc ngầm. Trúng thì trừ phần chênh lệch, tối đa 2, vào chỉ số đang cao hơn trong cặp. Trượt thì hiện "Trượt"/"Miss". Item `planchette` và boss tâm linh bắn được luồng tâm linh: tường chặn lúc bắn, trúng thì luồng bám theo người bị bắn và xuyên tường.

**Kiến trúc:**
- **Luật thuần trong `Game.Core`**, có EditMode test:
  - `CombatContest`: đọ xúc xắc.
  - `PairedDamage`: chia điểm bị trừ.
  - `PsychicRules` và `PsychicFlight`: chọn mục tiêu, thời gian chờ, đường bay.
- **Phía host:**
  - `CombatHits` (Game.Player) gom việc đọ, trừ, chớp sáng và báo kết quả cho cả cú vung lẫn luồng tâm linh.
  - `PsychicCaster` (NetworkBehaviour trên người chơi và boss) tính đường bay. Không dùng `NetworkObject` cho từng luồng.
- **Phía máy người chơi:** chỉ vẽ: `HitPopup` (số hoặc chữ nổi lên), `PsychicBoltView` (luồng), `PsychicHud`, và `TraitsHud` nhấp nháy.

**Công nghệ:** Unity 6000.7.1f1, URP 17.7, NGO, Input System, Blender 5.3.1.

**Thiết kế:** `docs/superpowers/specs/2026-12-23-combat-stat-damage-design.md`, đọc hết.

**Issue:** milestone 10 "Đánh nhau bằng xúc xắc ngầm, đòn tâm linh", #78–#82 tương ứng Task 1–5.

## Ràng buộc chung

- **Con số từ thiết kế:**
  - Xúc xắc: `Dice` có sẵn (mặt 0, 0, 1, 1, 2, 3), tối thiểu 1 viên.
  - Trúng khi tổng bên đánh **lớn hơn hẳn** tổng bên bị đánh. Sát thương = `min(2, chênh lệch)`.
  - Chỉ số tung: vật lý là Might đọ Might; tâm linh là Sanity đọ Sanity. Dùng `PlayerTraits.Level` (có cộng thưởng Item).
  - Quái: Shade 3 viên, boss 5 viên, dùng cả khi đánh lẫn khi đỡ.
  - Chia điểm bị trừ:
    - từng điểm, vào chỉ số **gốc** đang cao hơn trong cặp Might/Speed hoặc Sanity/Knowledge;
    - bằng nhau thì trừ Might hoặc Sanity.
  - Luồng tâm linh:
    - tầm 12 m, bay 9 m/s, mỗi lần bắn cách nhau 8 giây;
    - nón ngắm nửa góc 15°;
    - tới cách người bị bắn ≤ 0,5 m thì tính là chạm;
    - luồng trượt lệch hướng 10–20°.
- **Không đổi:**
  - cú vung: quả cầu trước mặt, cách nhau 0,7 giây với người chơi, 1,2 giây với quái;
  - máu boss 6 mỗi người sống;
  - luật chết (`HauntDeath`), luật chọn kẻ phản bội, voice, đèn pin.
- **Ngoài phạm vi:** âm thanh (#76), ảo giác (#77), hiện xúc xắc khi đánh nhau.
- **Quy ước:**
  - tài liệu tiếng Việt; code, tên file, commit tiếng Anh;
  - file code < 200 dòng;
  - mọi chữ đi qua bảng Localization "UI" (`tools/unity/localization/ui-strings.tsv`, rồi chạy `CreateLocalizationAssets`);
  - không máu me, không đồ sau khoảng năm 1900;
  - mô hình tự dựng ghi một dòng "self-made" trong `docs/art-credits.md`.
- **Lệnh** (chạy trong `~/Projects/indie-game`):
  - Biên dịch: `unity recompile .`, rồi `unity command console get | grep -o 'error CS[^"]*'`.
  - Test: `unity command test run --mode editor --filter Game.Tests.EditMode --filter-type Assembly > out.txt`. Đếm `\sPassed\s` và `\sFailed\s`. Một lớp test: `--filter Game.Tests.EditMode.<Lớp>`.
  - Generator: `unity command script run --wait --file tools/unity/<X>.cs --entry <X>.Run`.
  - Trước commit:
    - `git checkout -- ProjectSettings/ProjectSettings.asset Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`;
    - trả về HEAD những file chỉ đổi fileID (`MainMenu.unity`, `Survivor.controller`, `ShadeBody`/`BossBody.mat`);
    - không add `ProjectSettings/Packages/com.unity.dedicated-server/` và `com.unity.services.core/`.
- **Mỗi task xong:**
  - toàn bộ test xanh;
  - kiểm 2 bản chạy khi task ghi rõ, bằng các script trong scratchpad (`test-house-hd.sh`, `test-rite.py`). Mở cửa bằng `m9/explore_slow.py`, không mở dồn một lúc;
  - tick task kèm "Ghi chú khi làm";
  - commit "Refs #N".

## Điểm cần soi kỹ khi review

1. **Người bị bắn chết hoặc thành hồn ma khi luồng còn đang bay, hoặc giữa cú vung và lúc tính kết quả.** Phải không trừ gì và không hiện số. Test: Task 4 `Flight_fizzles_when_the_target_is_gone`, Task 1 `Zero_damage_leaves_the_sheet_unchanged`.
2. **Bắn tâm linh trước khi Haunt bắt đầu, khi là hồn ma, khi không có `planchette`, hoặc khi đang trong thời gian chờ.** Test: Task 4 `Cannot_cast_without_fight_life_item_or_cooldown`.
3. **Thưởng của Item lái điểm bị trừ vào chỉ số gốc đang thấp**, khiến người chơi chết sớm. `PairedDamage` chỉ nhận `TraitSheet` gốc. Ở Task 2, `PlayerLife.TakeHitServer` phải truyền `traits.Sheet`, không được dùng `Level` (có cộng thưởng). Reviewer soi dòng này, vì `PlayerLife` là NetworkBehaviour, không viết EditMode test được.
4. **Luồng tâm linh trúng Shade, boss hoặc người cùng phe**, hay boss tâm linh bắn kẻ phản bội. Test: Task 4 `Pick_ignores_allies_ghosts_hidden_far_and_off_aim`. Boss dùng `CombatRules.AreHostile(CombatSide.Monster, …)` ở Task 5.
5. **Sát thương tính hai lần** (ví dụ cả `CombatHits` lẫn `TakeHitServer` cùng trừ), hoặc kết quả trượt vẫn trừ máu quái. Test: Task 2 `Hit_applies_damage_once_and_miss_applies_none`.

---

### Task 1: Luật đọ xúc xắc và chia điểm bị trừ (Core)

**Files:**
- Create: `Assets/Game/Scripts/Core/CombatContest.cs`, `Assets/Game/Scripts/Core/PairedDamage.cs`
- Modify: `Assets/Game/Scripts/Core/CombatRules.cs` (bỏ `PlayerDamage`, `StrongMight`), `Assets/Game/Scripts/Core/MonsterKinds.cs` (đổi `Damage` thành `Dice`)
- Test: `Assets/Game/Tests/EditMode/CombatContestTests.cs`, `PairedDamageTests.cs`; sửa `CombatRulesTests.cs` và `MonsterKindsTests.cs`

**Interfaces:**
- Produces:
  - `enum AttackKind { Physical, Psychic }` (trong `CombatContest.cs`)
  - `CombatContest.MaxDamage = 2`
  - `CombatContest.DiceFor(int level) -> int` (≥ 1)
  - `CombatContest.RollTrait(AttackKind) -> Trait` (Might hoặc Sanity)
  - `CombatContest.DamageFor(int attackTotal, int defendTotal) -> int`
  - `CombatContest.Resolve(int attackerLevel, int defenderLevel, System.Random random) -> int` (0 là trượt; tung bên đánh trước, rồi bên bị đánh)
  - `PairedDamage.Apply(TraitSheet sheet, AttackKind kind, int damage) -> TraitSheet`
  - `MonsterStats.Dice` (thay cho `Damage`). Constructor đổi thành `(health, dice, speed, reach, cooldown)`.

- [x] **Bước 1: Viết test hỏng**

```csharp
[TestCase(5, 3, 2)] [TestCase(9, 3, 2)] [TestCase(4, 3, 1)] [TestCase(3, 3, 0)] [TestCase(2, 4, 0)]
public void Damage_is_the_difference_capped_at_two(int attack, int defend, int damage) =>
    Assert.That(CombatContest.DamageFor(attack, defend), Is.EqualTo(damage));

[TestCase(0, 1)] [TestCase(-2, 1)] [TestCase(5, 5)]
public void At_least_one_die(int level, int dice) => Assert.That(CombatContest.DiceFor(level), Is.EqualTo(dice));

[Test] public void Physical_rolls_might_psychic_rolls_sanity()
{
    Assert.That(CombatContest.RollTrait(AttackKind.Physical), Is.EqualTo(Trait.Might));
    Assert.That(CombatContest.RollTrait(AttackKind.Psychic), Is.EqualTo(Trait.Sanity));
}

[Test] public void Resolve_rolls_attacker_then_defender() // needs using System.Linq
{
    var expected = new System.Random(7);
    var attack = Dice.Roll(4, expected).Sum();
    var defend = Dice.Roll(1, expected).Sum();
    Assert.That(CombatContest.Resolve(4, 0, new System.Random(7)), Is.EqualTo(CombatContest.DamageFor(attack, defend)));
}
```

`PairedDamageTests`. Helper `Sheet(m, s, sa, k)` dựng `TraitSheet` từ các `TraitValue(level, 0)`.

```csharp
[Test] public void Even_pair_loses_might_first() =>
    Assert.That(PairedDamage.Apply(Sheet(4,4,4,4), AttackKind.Physical, 1), Is.EqualTo(Sheet(3,4,4,4)));
[Test] public void Higher_stat_takes_the_point() =>
    Assert.That(PairedDamage.Apply(Sheet(3,4,4,4), AttackKind.Physical, 1), Is.EqualTo(Sheet(3,3,4,4)));
[Test] public void Two_points_split_one_by_one() =>
    Assert.That(PairedDamage.Apply(Sheet(4,4,4,4), AttackKind.Physical, 2), Is.EqualTo(Sheet(3,3,4,4)));
[Test] public void Psychic_hits_sanity_then_knowledge() =>
    Assert.That(PairedDamage.Apply(Sheet(4,4,4,5), AttackKind.Psychic, 2), Is.EqualTo(Sheet(4,4,3,4)));
[Test] public void Zero_damage_leaves_the_sheet_unchanged() =>
    Assert.That(PairedDamage.Apply(Sheet(4,4,4,4), AttackKind.Physical, 0), Is.EqualTo(Sheet(4,4,4,4)));
[Test] public void Even_four_four_dies_on_the_fifth_point()
{
    var sheet = Sheet(4,4,4,4);
    for (var i = 1; i <= 5; i++)
    {
        var next = PairedDamage.Apply(sheet, AttackKind.Physical, 1);
        Assert.That(HauntDeath.Kills(sheet, next), Is.EqualTo(i == 5), $"point {i}");
        sheet = next;
    }
}
```

Trong `MonsterKindsTests`: thay các assert `Damage` bằng `shade.Dice == 3` và `boss.Dice == 5`. Trong `CombatRulesTests`: xoá test `PlayerDamage`.

- [x] **Bước 2:** Chạy `--filter Game.Tests.EditMode.CombatContestTests` và `PairedDamageTests`. Mong đợi: biên dịch lỗi vì thiếu kiểu. Viết stub trả 0 hoặc trả `sheet` cho tới khi biên dịch được, rồi chạy lại. Mong đợi: các assert FAIL.
- [x] **Bước 3: Cài đặt.**
  - `PairedDamage`: lặp `damage` lần. Mỗi lần so `sheet.Get(a).Level` với `sheet.Get(b).Level` (a = Might hoặc Sanity, b = Speed hoặc Knowledge) và trừ 1 vào chỉ số lớn hơn, bằng nhau thì trừ a, bằng `TraitSheet.Apply(trait, -1)`.
  - `MonsterKinds`: Shade dice 3, boss dice 5.
  - Sửa mọi chỗ gọi `PlayerDamage` và `Stats.Damage` để biên dịch được. Tạm thời `PlayerCombat` gây 1 sát thương, `MonsterBrain` gây 1; Task 2 thay hẳn.
- [x] **Bước 4:** Chạy toàn bộ EditMode. Mong đợi: tất cả PASS.
- [x] **Bước 5:** Commit `feat: dice contest and paired stat damage rules` "Refs #N".

**Ghi chú khi làm (Task 1):**
- Plan ghi sai một giá trị mong đợi: (4,4,4,5) bị tâm linh 2 điểm phải ra (4,4,3,4), không phải (4,4,4,3). Điểm 1 trừ Knowledge (5 > 4), lúc đó hai chỉ số bằng nhau nên điểm 2 trừ Sanity. Đã sửa cả test lẫn plan theo đúng spec.
- `Resolve_rolls_attacker_then_defender` đã xanh ngay từ lúc còn stub, vì stub luôn trả -1 cho cả hai vế. Test này chỉ có ý nghĩa khi `DamageFor` là hàm thật; các test khác đều đỏ đúng chỗ assert.
- Trường `traits` trong `PlayerCombat` tạm không dùng tới; Task 2 dùng lại để lấy level người tấn công.

---

### Task 2: Cú vung đọ xúc xắc, số hoặc chữ "Trượt" nổi lên, HUD nhấp nháy

**Files:**
- Modify:
  - `Assets/Game/Scripts/Core/CombatRules.cs` (`IDamageable`)
  - `Player/PlayerLife.cs`, `Player/PlayerCombat.cs`
  - `Haunt/Monster.cs`, `Haunt/MonsterBrain.cs`
  - `UI/TraitsHud.cs`
  - `tools/unity/CreatePlayerAndHouseScene.cs`, `tools/unity/CreateMonsterPrefabs.cs` (gắn `HitPopup`)
  - `tools/unity/localization/ui-strings.tsv`
  - test fake trong `LivingTests.cs` và `MeleeTargetingTests.cs`
- Create: `Assets/Game/Scripts/Player/CombatHits.cs`, `Assets/Game/Scripts/Player/HitPopup.cs`
- Test: `Assets/Game/Tests/EditMode/CombatHitsTests.cs`

**Interfaces:**
- Consumes: Task 1 `CombatContest`, `PairedDamage`, `AttackKind`, `MonsterStats.Dice`.
- Produces:
  - `IDamageable`:
    - `int DefenceLevel(AttackKind kind)`. Người chơi trả `traits.Level(CombatContest.RollTrait(kind))`; quái trả `Stats.Dice`.
    - `void TakeHitServer(int damage, AttackKind kind)`. Bỏ `TakeHitServer(int)`.
  - `CombatHits.Resolve(IDamageable target, int attackerLevel, AttackKind kind, System.Random random) -> int` (host; trả về sát thương đã gây).
  - `CombatHits.ServerRandom` (`System.Random` tĩnh của host).
  - `HitPopup.ShowServer(int damage)`: RPC tới mọi máy; 0 là "Trượt".

- [x] **Bước 1: Viết test hỏng.** `CombatHitsTests` dùng một fake `IDamageable` (không phải `MonoBehaviour`) để đếm số lần gọi `TakeHitServer` và tổng sát thương.

```csharp
[Test] public void Hit_applies_damage_once_and_miss_applies_none()
{
    var target = new Fake(defence: 0);
    var random = new System.Random(3);
    var damage = CombatHits.Resolve(target, 8, AttackKind.Physical, random);
    Assert.That(target.Calls, Is.EqualTo(damage > 0 ? 1 : 0));
    Assert.That(target.Taken, Is.EqualTo(damage));
    Assert.That(target.Kind, Is.EqualTo(AttackKind.Physical));
}
[Test] public void Dead_target_is_not_hit()
{
    var target = new Fake(defence: 0) { Alive = false };
    Assert.That(CombatHits.Resolve(target, 8, AttackKind.Physical, new System.Random(1)), Is.EqualTo(0));
    Assert.That(target.Calls, Is.EqualTo(0));
}
```

- [x] **Bước 2:** Chạy `CombatHitsTests`. Mong đợi: FAIL (sau khi thêm stub để biên dịch được).
- [x] **Bước 3: Cài đặt.**
  - `CombatHits.Resolve`: target chết thì trả 0.
  - Ngược lại tính `damage = CombatContest.Resolve(attackerLevel, target.DefenceLevel(kind), random)`.
  - `damage > 0` thì `target.TakeHitServer(damage, kind)` và gọi `HitFlash.FlashServer` nếu có.
  - Luôn gọi `HitPopup.ShowServer(damage)` nếu target là `Component` có `HitPopup`.
  - `PlayerLife.TakeHitServer(damage, kind)` gọi `traits.SetServer(PairedDamage.Apply(traits.Sheet, kind, damage))`. Đây là bộ chỉ số gốc; `HauntNetwork.Deaths` tự bắt cái chết.
  - `Monster.TakeHitServer(damage, kind)` trừ máu như cũ.
  - `PlayerCombat.AttackRpc` gọi `CombatHits.Resolve(target, traits.Level(Trait.Might), AttackKind.Physical, random)`.
  - `MonsterBrain` gọi `CombatHits.Resolve(target, monster.Stats.Dice, AttackKind.Physical, random)`.
  - `random` là một `System.Random` tĩnh của host trong `CombatHits` (`CombatHits.ServerRandom`).
- [x] **Bước 4: `HitPopup`.**
  - NetworkBehaviour, `[Rpc(SendTo.Everyone)] ShowRpc(int damage)`.
  - Hiện một chữ nổi trên đầu khoảng 1 giây: "-1" hoặc "-2", hay chữ của key `combat.miss`. Thêm dòng `combat.miss	Trượt	Miss` vào tsv.
  - Chữ quay về phía camera, mờ dần lên trên, cỡ đọc được trong tầm 8 m.
  - Gắn vào prefab người chơi và cả hai prefab quái trong hai generator, rồi chạy generator: `CreateLocalizationAssets`, `CreatePlayerAndHouseScene`, `CreateMonsterPrefabs`.
- [x] **Bước 5: `TraitsHud`.** Nhớ level của lần hiển thị trước. Chỉ số nào giảm thì nhãn của nó nhấp nháy khoảng 0,6 giây (đổi màu qua lại), chỉ trên máy người sở hữu.
- [x] **Bước 6:** Chạy toàn bộ EditMode. Mong đợi: PASS.
- [x] **Bước 7: Kiểm 2 bản chạy** (build Development mới):
  - `midnight_rite`: có cả trúng lẫn "Miss" sau khoảng 10 cú vung, và số hoặc chữ hiện trên cả hai máy.
  - Người sống 4/4 không chết sau 3 đòn trúng.
  - Speed bị trừ thì tốc độ chạy đo được (4 + 0,25 × Speed m/s) giảm theo.
  - `walls_hunger` vẫn đi tới kết quả "Heroes win".
- [x] **Bước 8:** Commit `feat: hidden dice contest for melee hits with hit and miss popups` "Refs #N".

**Ghi chú khi làm (Task 2):**
- `HitPopup` tách làm hai: `HitPopup` (Game.Player) chỉ gửi RPC và phát event `Shown`; `HitPopupHud` (Game.UI, gắn vào Hud) vẽ chữ. Lý do: chữ "Trượt"/"Miss" phải lấy từ bảng Localization, mà Game.Player không tham chiếu Localization.
- Chữ được chiếu từ vị trí 3D lên màn hình, nên luôn quay về phía người xem. Camera của người chơi ("Eyes") không gắn tag MainCamera, nên `HitPopupHud` lấy camera của người chơi trên máy mình, không dùng `Camera.main`.
- Người bị đánh không thấy chữ trên đầu chính mình, vì chữ nằm ngoài khung nhìn. Họ nhận tín hiệu qua HUD nhấp nháy.
- `CombatHits` hiện chữ và chớp sáng trước, rồi mới trừ máu. Lý do: quái chết thì bị despawn ngay trong `TakeHitServer`, RPC gọi sau đó sẽ hỏng.
- Plan ghi "người 4/4 không chết sau 3 đòn trúng" là sai: mỗi đòn trừ tối đa 2. Spec ghi chịu được 5 **điểm**. Đã kiểm theo spec: host 4/4 bị trừ 2 + 1 + 2 thì chết đúng ở điểm thứ 5.
- Chạy lại `CreateMenuAndNetworkAssets` và `CreatePlayerAndHouseScene` làm mất sương mù và tầm nhìn camera (`AtmosphereTests` đỏ). Phải chạy thêm `CreateAtmosphere` sau hai generator đó.
- Kết quả kiểm 2 bản chạy:
  - `midnight_rite`: có cả trúng lẫn trượt; chữ hiện trên máy người đánh, cả host lẫn client.
  - Kẻ phản bội 4/4 chết ở điểm thứ 5.
  - Speed tụt còn 3 thì chạy nhanh đo được 4,73–4,75 m/s (công thức: 4,75).
  - HUD của người bị trừ nhấp nháy khoảng 0,6 giây.
  - `walls_hunger` vẫn đi tới "Heroes win".
- Cân bằng (để bàn sau): boss 5 xúc xắc so với người chơi Might 4 thì 8 cú vung chỉ trúng 2. Đánh boss sẽ lâu hơn trước nhiều.

---

### Task 3: Item `planchette`

**Files:**
- Modify:
  - `Assets/Game/Scripts/Core/CardDefinition.cs` (`EffectKind.PsychicAttack`, `CardEffect.PsychicAttack`)
  - `Core/CardLibrary.cs` (thẻ và bộ Item)
  - `Core/ItemBonus.cs`
  - `Core/CardText.cs` (`PsychicAttackKey = "effect.psychic_attack"`)
  - `UI/CardPanelText.cs`
  - `tools/blender/build_pickups.py`
  - `tools/unity/localization/ui-strings.tsv`
  - `docs/art-credits.md`
  - `Assets/Game/Tests/EditMode/PickupModelCatalogTests.cs`
- Test: `ItemBonusTests.cs`, `CardPanelTextTests.cs`, `PickupModelCatalogTests.cs`

**Interfaces:**
- Produces: `ItemBonus.HasPsychicAttack(IEnumerable<string> items) -> bool`; thẻ `"planchette"` (CardKind.Item).

- [x] **Bước 1: Viết test hỏng.**

```csharp
[Test] public void Planchette_grants_the_psychic_attack_and_no_trait()
{
    Assert.That(ItemBonus.HasPsychicAttack(new[] { "planchette" }), Is.True);
    Assert.That(ItemBonus.HasPsychicAttack(new[] { "tonic", "spare_walkie" }), Is.False);
    foreach (var trait in new[] { Trait.Might, Trait.Speed, Trait.Sanity, Trait.Knowledge })
        Assert.That(ItemBonus.For(trait, new[] { "planchette" }), Is.EqualTo(0));
}
[Test] public void Item_deck_holds_one_planchette() =>
    Assert.That(CardLibrary.DeckFor(CardKind.Item).Count(id => id == "planchette"), Is.EqualTo(1));
```

Trong `CardPanelTextTests`: `KeysFor(Card("planchette"), 0)` tương đương `{ "card.planchette.title", "card.planchette.body", "effect.psychic_attack" }`.

- [x] **Bước 2:** Chạy các lớp test đó. Mong đợi: FAIL.
- [x] **Bước 3: Cài đặt thẻ và chữ.**
  - `Flat("planchette", CardKind.Item, CardEffect.PsychicAttack)`, thêm một lần vào bộ Item.
  - Thêm vào tsv:

```
card.planchette.title	Bàn cầu cơ	Planchette
card.planchette.body	Miếng gỗ nhỏ tự trượt về phía người gần nhất.	The little board slides toward whoever is nearest.
effect.psychic_attack	Có đòn tâm linh (chuột phải)	Psychic attack (right mouse)
```

- [x] **Bước 4: Mô hình.**
  - Hàm `planchette()` trong `build_pickups.py`: miếng gỗ hình trái tim dài khoảng 0,12 m, 3 chân nhỏ, một lỗ tròn có mắt kính.
  - Mô hình có 400–4000 tam giác, chất liệu gỗ sẫm có sẵn.
  - Chạy Blender như các món khác, rồi `CreatePickupModels`.
  - Trong `PickupModelCatalogTests`, test `Pickup_models_have_more_detail` đổi nguồn sang `OldTriangles.Keys`. `planchette` vẫn được `Every_item_and_omen_has_a_model_without_colliders` kiểm.
  - Thêm dòng "self-made" vào `docs/art-credits.md`.
- [x] **Bước 5:** Chạy `CreateLocalizationAssets`, rồi toàn bộ EditMode. Mong đợi: PASS, kể cả `LocalizationCoverageTests`.
- [x] **Bước 6:** Commit `feat: planchette item that grants the psychic attack` "Refs #N".

**Ghi chú khi làm (Task 3):**
- Bộ Item giờ có 6 thẻ. Đã đổi test cũ `Decks_have_six_events_five_items_four_omens` thành `..._six_items_...`.
- `Pickup_models_have_more_detail` chỉ kiểm 8 món cũ (`OldTriangles.Keys`). `planchette` có test riêng `Planchette_model_is_detailed_but_light` (400–4000 tam giác); mô hình hiện có 2084 tam giác, 0,10 × 0,125 m, cao 0,022 m.
- Tấm gỗ trái tim dựng bằng `heart_slab`: đường cong tham số, mặt trên và dưới là quạt tam giác từ một điểm bên trong. Nếu để Blender tự chia mặt lõm thì FBX sinh gai.
- Chỉ dựng riêng `planchette` (script bọc ngoài repo, gọi `MODELS["planchette"]`), để 8 FBX cũ không bị xuất lại.

---

### Task 4: Đòn tâm linh của người chơi

**Files:**
- Create:
  - `Assets/Game/Scripts/Core/PsychicRules.cs`, `Core/PsychicFlight.cs`
  - `Player/PsychicCaster.cs` (host: thời gian chờ, chọn mục tiêu, đường bay)
  - `Player/PlayerPsychic.cs` (nút bấm của người sở hữu)
  - `Player/PsychicBoltView.cs` (vẽ luồng trên máy người chơi)
  - `UI/PsychicHud.cs`
- Modify:
  - `Assets/Game/Input/GameControls.inputactions` (action `PsychicAttack`, `<Mouse>/rightButton`)
  - `tools/unity/CreatePlayerAndHouseScene.cs`, `tools/unity/CreateMenuAndNetworkAssets.cs`
  - `ui-strings.tsv`
- Test: `Assets/Game/Tests/EditMode/PsychicRulesTests.cs`, `PsychicFlightTests.cs`

**Interfaces:**
- Consumes: Task 2 `CombatHits.Resolve`, `HitPopup`; Task 3 `ItemBonus.HasPsychicAttack`.
- Produces:
  - `PsychicRules`: hằng số `Range = 12f`, `BoltSpeed = 9f`, `Cooldown = 8f`, `AimHalfAngle = 15f`, `ArriveDistance = 0.5f`, `MissMinAngle = 10f`, `MissMaxAngle = 20f`.
  - `readonly struct PsychicCandidate(Vector3 position, bool hostile, bool alive, bool visible)`.
  - `PsychicRules.PickTarget(Vector3 origin, Vector3 aim, IReadOnlyList<PsychicCandidate> candidates) -> int`. Trả chỉ số của người có góc so với tâm ngắm nhỏ nhất, hoặc -1 nếu không có ai hợp lệ.
  - `PsychicRules.CanCast(bool canFight, bool alive, bool hasItem, double now, double readyAt) -> bool`.
  - `PsychicRules.MissDirection(Vector3 toTarget, System.Random random) -> Vector3`.
  - `enum FlightState { Flying, Arrived, Fizzled }`; `PsychicFlight.Advance(ref Vector3 position, Vector3 target, bool targetAlive, float deltaTime) -> FlightState`.
  - `PsychicCaster.TryCastServer(Vector3 origin, Vector3 aim, int attackerLevel) -> bool`, cùng `NetworkVariable<double> ReadyAt` (giờ máy chủ, ai cũng đọc được).

- [x] **Bước 1: Viết test hỏng.**

```csharp
[Test] public void Pick_ignores_allies_ghosts_hidden_far_and_off_aim()
{
    var o = Vector3.zero; var aim = Vector3.forward;
    var list = new[]
    {
        new PsychicCandidate(new Vector3(0, 0, 5), hostile: false, alive: true, visible: true),
        new PsychicCandidate(new Vector3(0, 0, 6), true, false, true),
        new PsychicCandidate(new Vector3(0, 0, 7), true, true, false),
        new PsychicCandidate(new Vector3(0, 0, 12.5f), true, true, true),
        new PsychicCandidate(new Vector3(5, 0, 5), true, true, true),
    };
    Assert.That(PsychicRules.PickTarget(o, aim, list), Is.EqualTo(-1));
}
[Test] public void Pick_prefers_the_one_closest_to_the_aim()
{
    var list = new[]
    {
        new PsychicCandidate(new Vector3(1.5f, 0, 8), true, true, true),
        new PsychicCandidate(new Vector3(0.2f, 0, 10), true, true, true),
    };
    Assert.That(PsychicRules.PickTarget(Vector3.zero, Vector3.forward, list), Is.EqualTo(1));
}
[Test] public void Cannot_cast_without_fight_life_item_or_cooldown()
{
    Assert.That(PsychicRules.CanCast(true, true, true, 10, 10), Is.True);
    Assert.That(PsychicRules.CanCast(false, true, true, 10, 0), Is.False);
    Assert.That(PsychicRules.CanCast(true, false, true, 10, 0), Is.False);
    Assert.That(PsychicRules.CanCast(true, true, false, 10, 0), Is.False);
    Assert.That(PsychicRules.CanCast(true, true, true, 9.9, 10), Is.False);
}
[Test] public void Miss_veers_between_ten_and_twenty_degrees()
{
    var random = new System.Random(5);
    for (var i = 0; i < 50; i++)
    {
        var angle = Vector3.Angle(Vector3.forward, PsychicRules.MissDirection(Vector3.forward * 6, random));
        Assert.That(angle, Is.InRange(10f, 20f));
    }
}
```

`PsychicFlightTests`:
- `Flight_moves_at_bolt_speed`: sau 0,1 giây đi được 0,9 m về phía mục tiêu.
- `Flight_arrives_within_half_a_metre`: trả `Arrived` khi còn ≤ 0,5 m.
- `Flight_fizzles_when_the_target_is_gone`: `targetAlive = false` thì trả `Fizzled` và không đổi vị trí.
- `Flight_follows_a_moving_target`: đổi mục tiêu giữa chừng thì hướng bay đổi theo. Đường bay không dính tới va chạm vật lý, tức là xuyên tường.

- [x] **Bước 2:** Chạy hai lớp test. Mong đợi: FAIL.
- [x] **Bước 3:** Cài đặt `PsychicRules` và `PsychicFlight` để test PASS.
- [x] **Bước 4: `PsychicCaster` (host).** `TryCastServer`:
  1. Kiểm `PsychicRules.CanCast(...)`:
     - `canFight` = `PlayerLife.CanFight` (người chơi) hoặc `true` (boss);
     - `hasItem` = `ItemBonus.HasPsychicAttack(bag.Items)` (người chơi) hoặc `true` (boss).
  2. Gom ứng viên là người chơi còn sống, phe đối địch với `Side` của caster.
     - Người chơi so phe bằng `CombatRules.AreHostile(life.Side, …)`; boss dùng `CombatSide.Monster`.
     - `visible` = `Physics.Linecast` từ `origin` tới ngực người kia (cao 1,4 m), `QueryTriggerInteraction.Ignore`, không vướng collider nào ngoài của chính người kia và của caster. Đồ vật (layer `Props`) cũng chặn.
  3. `PickTarget`. Nếu -1 thì trả false, không tính lượt chờ.
  4. Đặt `ReadyAt = now + Cooldown`. Tung `damage = CombatContest.Resolve(attackerLevel, target.DefenceLevel(Psychic), CombatHits.ServerRandom)`, nhưng chưa trừ.
  5. **Trúng:** thêm vào danh sách bay. Mỗi frame `PsychicFlight.Advance` tới ngực người kia.
     - `Arrived` thì `target.TakeHitServer(damage, Psychic)`, `HitFlash`, `HitPopup.ShowServer(damage)`.
     - `Fizzled` thì bỏ, không hiện gì.
  6. **Trượt:** gửi `HitPopup.ShowServer(0)` trễ `khoảng cách / BoltSpeed` giây.
  7. Cả hai trường hợp gửi `[Rpc(SendTo.Everyone)] BoltRpc(NetworkObjectReference target, Vector3 origin, Vector3 direction, bool homing)`. `direction` = `MissDirection` khi trượt.

  Sát thương được tính lúc bắn, đúng theo thiết kế: trúng hay trượt quyết định lúc bắn.
- [x] **Bước 5: `PsychicBoltView` và `PlayerPsychic`.**
  - `PsychicBoltView` (máy người chơi) vẽ vệt sáng tím mờ:
    - `homing` thì bám theo người kia với `BoltSpeed`, xuyên tường, tắt khi tới nơi;
    - không `homing` thì bay thẳng theo `direction`, tắt khi chạm tường (raycast trên máy người chơi) hoặc khi đã đi 12 m.
  - `PlayerPsychic` (người sở hữu): khi bấm `PsychicAttack` và chuột đang khoá thì gửi `CastRpc()`. Host gọi `caster.TryCastServer(eyes.position, eyes.forward, traits.Level(Trait.Sanity))`.
  - Gắn `PsychicCaster`, `PlayerPsychic` và `PsychicBoltView` vào prefab người chơi.
- [x] **Bước 6: `PsychicHud`.** Chỉ hiện khi túi có `planchette`:
  - sẵn sàng: `hud.psychic_ready	Chuột phải: đòn tâm linh	Right mouse: psychic attack`;
  - đang chờ: `hud.psychic_cooldown	Đòn tâm linh: {0} giây	Psychic attack: {0}s`, đọc `ReadyAt` so với `NetworkManager.ServerTime.Time`.
  - Gắn vào HUD trong `CreateMenuAndNetworkAssets`, rồi chạy các generator liên quan.
- [x] **Bước 7:** Chạy toàn bộ EditMode. Mong đợi: PASS.
- [x] **Bước 8: Kiểm 2 bản chạy** (`midnight_rite`; dùng `script eval` gọi `PlayerBag.TryAddServer("planchette")` cho kẻ phản bội rồi cho người sống):
  - Không bắn được người đứng sau tường: không có luồng, không mất lượt chờ.
  - Bắn trúng rồi người kia chạy vào sau tường: luồng vẫn bám tới, Sanity hoặc Knowledge bị trừ.
  - Có luồng trượt lệch hướng rồi tan, và chữ "Miss" hiện.
  - Bấm liền tay trong 8 giây: chỉ ra một luồng.
  - Trước Haunt và khi là hồn ma: không bắn được.
- [x] **Bước 9:** Commit `feat: psychic homing attack from the planchette` "Refs #N".

**Ghi chú khi làm (Task 4):**
- `CombatHits` tách thêm `Apply(target, damage, kind)`: hiện chữ, chớp sáng, trừ chỉ số. Đòn cận chiến gọi lúc vung; luồng tâm linh gọi lúc tới nơi (trúng) hoặc sau `khoảng cách / 9` giây (trượt).
- Máy người chơi gửi hướng ngắm (`eyes.forward` của chính họ) trong `CastRpc`; host lấy điểm xuất phát từ `eyes` của mình. Host vẫn kiểm góc ngắm, tầm 12 m và tầm nhìn.
- Tầm nhìn: `RaycastNonAlloc` từ mắt tới ngực (1,4 m), bỏ qua collider của người bắn và người bị nhắm; mọi collider khác (tường, đồ vật) đều chặn.
- Material của luồng (`Materials/PsychicBolt.mat`, URP Unlit trong suốt) do `Editor/PsychicBoltBuilder` tạo. `AddCaster` gắn `PsychicBoltView` và `PsychicCaster`; Task 5 dùng lại cho boss.
- Luồng trượt bỏ qua collider của người bị nhắm, để ở cự ly gần không trông như trúng.
- `PsychicHud` chỉ hiện khi túi có `planchette` **và** đang được đánh (Haunt, còn sống). Trước Haunt cầm `planchette` cũng không hiện, vì lúc đó chưa bắn được.
- Kết quả kiểm 2 bản chạy (`midnight_rite`, host là người sống cầm `planchette`):
  - Trước Haunt: không bắn, `ReadyAt` = 0, HUD ẩn.
  - Kẻ phản bội đứng sau tường (raycast chạm `WallRight`, `WallLeft`): không có luồng, không mất lượt chờ.
  - 4 lần bắn, mỗi lần kẻ phản bội chạy ra sau tường ngay sau khi bắn: Sanity 4 → 3 → 2 (K 3) → trượt ("Miss") → chết ở điểm thứ 5. Luồng vẫn bám tới sau tường. Máy client thấy 1 luồng mỗi lần.
  - HUD: "Chuột phải: đòn tâm linh", rồi "Đòn tâm linh: 6 giây".
  - Bấm 4 lần liền: `ReadyAt` chỉ tính theo cú đầu.
  - Hồn ma: không bắn, HUD ẩn.

---

### Task 5: Boss tâm linh, tài liệu

**Files:**
- Modify:
  - `Assets/Game/Scripts/Core/HauntScenarios.cs` (`HauntScenario.BossAttack`, mặc định `AttackKind.Physical`)
  - `Haunt/Monster.cs` (`AttackKind Attack`, `UsePsychicServer()`)
  - `Haunt/MonsterBrain.cs`, `Haunt/WallsHungerScenario.cs`
  - `tools/unity/CreateMonsterPrefabs.cs` (gắn `PsychicCaster` và `PsychicBoltView` vào boss)
  - `docs/superpowers/plans/2026-12-17-demo-roadmap.md`
- Test: `HauntScenariosTests.cs` (hoặc lớp test của `HauntScenarios` đang có)

**Interfaces:**
- Consumes: Task 4 `PsychicCaster.TryCastServer`.
- Produces:
  - `HauntScenario(string id, bool hasTraitor, AttackKind bossAttack = AttackKind.Physical)`
  - `Monster.Attack`
  - `Monster.UsePsychicServer()`

- [x] **Bước 1: Viết test hỏng.** `Existing_scenarios_keep_physical_bosses`: `HauntScenarios.Find("walls_hunger")?.BossAttack == AttackKind.Physical`, và tương tự với `midnight_rite`.
- [x] **Bước 2:** Chạy. Mong đợi: lỗi biên dịch, rồi FAIL sau khi thêm stub.
- [x] **Bước 3: Cài đặt.**
  - `WallsHungerScenario` gọi `boss.UsePsychicServer()` khi `scenario.BossAttack == Psychic`.
  - `MonsterBrain`, nhánh `monster.Attack == Psychic`:
    - vẫn đi theo người sống gần nhất như cũ;
    - không vung đòn;
    - mỗi lần suy nghĩ gọi `caster.TryCastServer(head, hướng tới mục tiêu, monster.Stats.Dice)`. Phần chọn người nhìn thấy trong 12 m, thời gian chờ 8 giây và phe `CombatSide.Monster` đều nằm trong caster.
  - Shade luôn đánh vật lý; chỉ boss có `PsychicCaster`.
- [x] **Bước 4:** Chạy `CreateMonsterPrefabs`, rồi toàn bộ EditMode. Mong đợi: PASS.
- [x] **Bước 5: Kiểm 2 bản chạy** (`walls_hunger`, `script eval` gọi `UsePsychicServer()` trên boss vừa sinh):
  - Boss bắn người sống trong tầm nhìn.
  - Không bắn người đứng sau tường.
  - Boss vật lý mặc định vẫn vung đòn và hiện số hoặc chữ "Miss".
- [x] **Bước 6: Tài liệu.**
  - Thêm dòng M10 vào roadmap: "Đánh nhau bằng xúc xắc ngầm, đòn tâm linh", kèm kết quả kiểm.
  - Plan này có "Ghi chú khi làm" cho từng task.
- [x] **Bước 7:** Commit `feat: psychic boss option and combat docs` "Refs #N".

**Ghi chú khi làm (Task 5):**
- Chỉ boss có `PsychicCaster`/`PsychicBoltView` (gắn bằng `PsychicBoltBuilder.AddCaster` trong `CreateMonsterPrefabs`). `UsePsychicServer()` báo lỗi nếu quái không có caster.
- Boss tâm linh bắn từ đầu (cao 1,7 m), nhắm người sống gần nhất; caster tự kiểm tầm nhìn, tầm 12 m và thời gian chờ 8 giây.
- Prefab boss đổi danh sách NetworkBehaviour, nên bản build của client phải build lại cùng lúc.
- Kết quả kiểm 2 bản chạy (`walls_hunger`):
  - Boss vật lý mặc định: đứng cạnh client 5 giây thì vung 4 đòn (0, 2, 0, 0); client 4/4 còn 3/3; chữ hiện trên cả hai máy.
  - Gọi `UsePsychicServer()` khi host đứng sau tường: `TryCastServer` trả false (raycast chạm `WallRight`, `WallLeft`), `ReadyAt` vẫn 0.
  - Boss tâm linh đuổi theo client, bắn mỗi 8 giây: 0 (Miss), 2, 2, 2. Client 4/4 Sanity/Knowledge chết ở điểm thứ 5.
- Thấy thêm: một đòn 2 điểm làm chết ở điểm thứ nhất thì điểm thứ hai vẫn trừ tiếp (Sanity 1, Knowledge 1). Người chơi lúc đó đã là hồn ma nên không ảnh hưởng gì.

## Review cuối

- Review toàn nhánh (reviewer opus, ngữ cảnh mới): không có lỗi Critical.
- Đã sửa trong commit `14a4412`. Mỗi lỗi có test thấy đỏ trước rồi mới xanh; cả bộ test 1146/1146.
  - Boss tâm linh chọn người gần nhất mà nó nhìn thấy trong tầm 12 m (`PsychicRules.PickNearest`), không còn áp nón ngắm của người chơi.
  - Có test cho nhánh trượt của `CombatHits.Apply`.
  - Chữ trúng/trượt bị ẩn khi tường chắn giữa camera và mục tiêu (`PopupSight.Clear`).
- Để sau:
  - Cấp phát bộ nhớ mỗi khung hình (`HasPsychicAttack`).
  - `FindObjectsByType` chạy mỗi lần bắn.
  - Bolt đang bay vẫn trừ chỉ số khi Haunt đã kết thúc.
  - Ô chỉ số nháy với mọi lần giảm, không chỉ khi trúng đòn.
  - planchette vô dụng trong `walls_hunger`.
  - `CastRpc` vẫn gửi khi không bắn được.
  - Chữ "Miss" dự phòng là tiếng Anh cứng.
  - Client sửa đổi có thể tự ngắm hướng.
  - `build_pickups.py` dài 222 dòng.
  - Chưa thử `CastRpc` từ client ở xa.
  - Host và client phải build cùng commit.
