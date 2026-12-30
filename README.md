# Top-Down Shooter

Unity ve C# ile tek başıma geliştirdiğim 2D, zombi temalı dalga savunma oyunu.
Oyuncu dükkândan karakter alır, haritaya yerleştirir, aynı karakterleri birleştirerek güçlendirir ve 20 dalga boyunca hayatta kalmaya çalışır.

- **Geliştirme dönemi:** Kasım 2024 - Ekim 2025
- **Durum:** Oynanabilir demo
- **Motor:** Unity 2022.3.12f1 (URP, 2D)

## Oynanış

- 5 karakter: human, Survivor, Shooter, Officer, Tank (bazıları koşul tamamlanınca açılır)
- 3 sınıf: Ranged, Brawler, Gold Digger; aynı sınıftan karakterler birlikte bonus verir
- Aynı seviyedeki 3 aynı karakter birleşip bir üst seviyeye çıkar
- Seviyeye göre değişen olasılıklarla çalışan karakter dükkânı
- Dalga aralarında eşya seçimi ve karaktere eşya verme

## Teknik yapı

| Konu | Nerede |
| --- | --- |
| Object pooling (generic `ObjectPool<T>`) | `Assets/Scripts/ObjectPoolSystem` |
| Katmanlı state machine | `Assets/Scripts/StateMachineSystem` |
| Bileşen tabanlı silah ve mermi sistemi | `Assets/Scripts/WeaponSystem`, `Assets/Scripts/ProjectileSystem` |
| Karakter birleştirme | `Assets/Scripts/MergeSystem` |
| Dükkân | `Assets/Scripts/MarketManagement` |
| Dalga ve seviye yönetimi | `Assets/Scripts/LevelManagement` |
| Sahne yükleme ve başlatma | `Assets/Scripts/LoadingSystem` |

Karakter, silah, eşya, sınıf ve dalga verileri ScriptableObject olarak tutulur; yeni içerik çoğunlukla veri ekleyerek tanımlanır.

## Çalıştırma

1. Projeyi Unity **2022.3.12f1** ile açın.
2. `Assets/Scenes/BootStrapScene` sahnesini açıp Play'e basın.

## Kullanım hakkı

Kod Yunus Emre Güner'e aittir. Görseller sahiplerine aittir, ayrıntı için [CREDITS.md](CREDITS.md).
