using System;
using UnityEngine;
namespace Brainrot
{
    [CreateAssetMenu(menuName="TungTung/Game Balance",fileName="GameBalance")]
    public sealed class GameBalance : ScriptableObject
    {
        public const string ResourcePath = "GameBalance";
        static GameBalance fallback;
        public static GameBalance Current {
            get {
                if (GameManager.Instance != null && GameManager.Instance.Balance != null) return GameManager.Instance.Balance;
                if (fallback == null) {
                    fallback = Resources.Load<GameBalance>(ResourcePath);
                    if (fallback == null) { fallback = CreateInstance<GameBalance>(); fallback.hideFlags = HideFlags.DontSave; }
                }
                return fallback;
            }
        }
        [Tooltip("Начальные параметры героя для нового забега на маленьком острове.")]
        public PlayerTuning Player = new PlayerTuning();
        [Min(.1f),Tooltip("Размер модели игрока. 1 — базовый размер; применяется сразу. Не меняет дальность ударов.")]
        public float PlayerModelScale=1;
        [Min(.1f),Tooltip("Общий размер моделей всех врагов. Умножается на размер выбранного типа врага.")]
        public float EnemyModelScale=1;
        public ThirdPersonCameraTuning Camera = new ThirdPersonCameraTuning();
        public CrowdTuning Crowd = new CrowdTuning();
        public StaminaTuning Stamina = new StaminaTuning();
        public CombatTuning Combat = new CombatTuning();
        public BoomerangTuning Boomerang = new BoomerangTuning();
        public CombatFeelTuning Feedback = new CombatFeelTuning();
        public HeartDropTuning Hearts = new HeartDropTuning();
        public CoinTuning Coins = new CoinTuning();
        public SahurAnimationTuning SahurAnimation = new SahurAnimationTuning();
        public WaveTuning Waves = new WaveTuning();
        public IntermissionTuning Intermission = new IntermissionTuning();
        public BodyTuning Bodies = new BodyTuning();
        public OctopusTuning Octopus = new OctopusTuning();
        public OrcaladonTuning Orcaladon = new OrcaladonTuning();
        public SpawnTuning Spawning = new SpawnTuning();
        public ExplorationTuning Exploration = new ExplorationTuning();
        public ProgressionTuning Progression = new ProgressionTuning();
        public BossTuning Bosses = new BossTuning(); // Legacy timer bosses remain disabled.
        public IslandBossTuning IslandBosses = new IslandBossTuning();
        public OceanTuning Ocean = new OceanTuning();
        public EnemyTuning Normal = new EnemyTuning();
        public EnemyTuning Fast = new EnemyTuning { Health=35,Speed=4.1f,Damage=11,CanCharge=true,ChargeMinDistance=4,ChargeMaxDistance=10,ChargeWindup=1.05f,ChargeSpeed=14,ChargeDuration=.5f,ChargeCooldown=7,Experience=10 };
        public EnemyTuning Tank = new EnemyTuning { Health=155,Speed=2.1f,Damage=18,MeleeWindup=.95f,Recovery=1.6f,KnockbackResistance=2,Experience=20 };
        public EnemyTuning MiniBoss = new EnemyTuning { Health=500,Speed=2.8f,Damage=22,AttackRange=2.5f,MeleeWindup=.9f,Recovery=1.4f,KnockbackResistance=4,HitStagger=0,Experience=100 };
        public EnemyTuning King = new EnemyTuning { Health=2000,Speed=2.6f,Damage=30,AttackRange=3.2f,MeleeWindup=1.1f,Recovery=1.6f,KnockbackResistance=6,HitStagger=0,Experience=300 };

        public EnemyTuning BlueOctopus=new EnemyTuning {Health=75,Speed=3,Damage=0,Experience=0};
        public EnemyTuning OrcaladonEnemy=new EnemyTuning {Health=100,Speed=2.2f,Damage=30,AttackRange=3.8f,MeleeWindup=.85f,Recovery=.65f,KnockbackResistance=4,HitStagger=.1f,Experience=0};
        public EnemyTuning Lirili = new EnemyTuning {Health=100,Speed=2.4f,Damage=16,CanCharge=true,ChargeWindup=1.2f,ChargeSpeed=11,ChargeDuration=.7f,ChargeCooldown=7,KnockbackResistance=1.6f,Experience=18};
        public EnemyTuning Patapim = new EnemyTuning {Health=150,Speed=1.9f,Damage=23,AttackRange=3,MeleeWindup=1.1f,Recovery=1.6f,KnockbackResistance=1.8f,Experience=25};
        public EnemyTuning Cappuccino = new EnemyTuning {Health=85,Speed=3.7f,Damage=19,CanCharge=true,ChargeWindup=.7f,ChargeSpeed=14,ChargeDuration=.3f,ChargeCooldown=4,Recovery=.8f,Experience=30};
        public EnemyTuning Crocodilo = new EnemyTuning {Health=210,Speed=2.6f,Damage=28,CanCharge=true,ChargeWindup=1.3f,ChargeSpeed=12,ChargeDuration=.65f,ChargeCooldown=7,AttackRange=2.5f,KnockbackResistance=2,Experience=40};

        [SerializeField,HideInInspector] int heroFeelVersion;
        public bool UpgradeHeroFeel(){
            if(heroFeelVersion>=1)return false;
            // Upgrade factory values only; hand-tuned settings are never replaced.
            if(Camera==null)Camera=new ThirdPersonCameraTuning();if(Feedback==null)Feedback=new CombatFeelTuning();
            if(Mathf.Approximately(Camera.ChargeZoomDistance,.65f))Camera.ChargeZoomDistance=1.65f;
            if(Mathf.Approximately(Camera.ChargeZoomInSpeed,3))Camera.ChargeZoomInSpeed=6;
            if(Mathf.Approximately(Camera.ChargeZoomOutSpeed,14))Camera.ChargeZoomOutSpeed=26;
            if(Mathf.Approximately(Feedback.ChargeFovReduction,5))Feedback.ChargeFovReduction=17;
            if(Mathf.Approximately(Feedback.ChargeInSeconds,.45f))Feedback.ChargeInSeconds=.32f;
            if(Mathf.Approximately(Feedback.ReleaseSeconds,.14f))Feedback.ReleaseSeconds=.10f;
            if(Mathf.Approximately(Feedback.ImpactFovKick,1.8f))Feedback.ImpactFovKick=3.4f;
            if(Mathf.Approximately(Feedback.HitShake,.12f))Feedback.HitShake=.18f;
            if(Mathf.Approximately(Feedback.HitShakeSeconds,.16f))Feedback.HitShakeSeconds=.18f;
            if(Mathf.Approximately(Feedback.HitPosePauseSeconds,.045f))Feedback.HitPosePauseSeconds=.06f;
            heroFeelVersion=1;return true;
        }
        void OnEnable(){EnsureExploration();UpgradeHeroFeel();}
        public void EnsureExploration(){if(IslandBosses==null)IslandBosses=new IslandBossTuning();IslandBosses.Ensure();if(Boomerang==null)Boomerang=new BoomerangTuning();if(Intermission==null)Intermission=new IntermissionTuning();if(Coins==null)Coins=new CoinTuning();if(Hearts==null)Hearts=new HeartDropTuning();if(Feedback==null)Feedback=new CombatFeelTuning();if(Crowd==null)Crowd=new CrowdTuning();if(Camera==null)Camera=new ThirdPersonCameraTuning();if(Camera.MaxPitch<=0){Camera.MinPitch=-20;Camera.MaxPitch=65;}if(Stamina==null)Stamina=new StaminaTuning();if(Exploration==null)Exploration=new ExplorationTuning();if(Waves==null)Waves=new WaveTuning();if(Bodies==null)Bodies=new BodyTuning();if(Octopus==null)Octopus=new OctopusTuning();if(Orcaladon==null)Orcaladon=new OrcaladonTuning();if(OrcaladonEnemy==null)OrcaladonEnemy=new EnemyTuning {Health=100,Speed=2.2f,Damage=30,AttackRange=3.8f,MeleeWindup=.85f,Recovery=.65f,KnockbackResistance=4,HitStagger=.1f,Experience=0};if(SahurAnimation==null)SahurAnimation=new SahurAnimationTuning();}
        public EnemyTuning Enemy(EnemyKind kind) {
            switch (kind) { case EnemyKind.Orcaladon:return OrcaladonEnemy;case EnemyKind.BlueberrinniOctopusini:return BlueOctopus;case EnemyKind.LiriliLarila:return Lirili;case EnemyKind.BrrBrrPatapim:return Patapim;case EnemyKind.CappuccinoAssassino:return Cappuccino;case EnemyKind.BombardiroCrocodilo:return Crocodilo;case EnemyKind.Fast:return Fast;case EnemyKind.Tank:return Tank;case EnemyKind.MiniBoss:return MiniBoss;case EnemyKind.King:return King;default:return Normal; }
        }
        public int RequiredXp(int level) {
            double n=Math.Max(0,(double)level-1);
            double value=Progression.FirstLevelXp + Progression.XpLinearGrowth*n + Progression.XpQuadraticGrowth*n*n;
            if(double.IsNaN(value)||double.IsInfinity(value))return int.MaxValue;
            return (int)Math.Min(int.MaxValue,Math.Max(1,Math.Ceiling(value)));
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetCached(){fallback=null;}
    }
    [Serializable] public sealed class IntermissionTuning
    {
        [Range(1.5f,6),Tooltip("Дистанция открытия лавки по E, м.")]public float InteractionRadius=3;
        [Range(.35f,3),Tooltip("Сколько удерживать F для начала следующей волны, с.")]public float StartHoldSeconds=1;
        [Range(.2f,1.5f),Tooltip("Длительность появления торговой лавки, с.")]public float SpawnSeconds=.6f;
        [Tooltip("Предпочтительное место лавки на острове; при появлении проверяется свобода площадки.")]public Vector3 Position=new Vector3(5,0,3);
    }
    [Serializable] public sealed class ThirdPersonCameraTuning {
        [Tooltip("Приближать камеру перед препятствиями.")]public bool ObstacleCollision=true;
        [Range(.08f,.6f),Tooltip("Радиус проверки свободного места вокруг камеры.")]public float CollisionRadius=.24f;
        [Range(.01f,.3f),Tooltip("Отступ камеры от препятствия.")]public float CollisionPadding=.08f;
        [Range(1,20),Tooltip("Плавность возврата камеры после препятствия.")]public float CollisionReturnSpeed=7;
        [Tooltip("Слои препятствий камеры; игрок, враги и триггеры исключаются автоматически.")]public LayerMask CollisionMask=~0;
        [Min(2),Tooltip("Расстояние камеры за правым плечом.")]public float Distance=4.5f;
        [Range(-3,3),Tooltip("Смещение к правому плечу; отрицательное значение — слева.")]public float ShoulderOffset=.8f;
        [Range(0,2),Tooltip("Высота точки камеры над головой с учётом размера модели.")]public float HeightAboveHead=.25f;
        [Range(-60,80),Tooltip("Начальный наклон камеры; ограничивается нижним и верхним пределами.")]public float InitialPitch=10;
        [Range(-60,0),Tooltip("Нижний предел вертикального вращения. Отрицательный угол позволяет посмотреть вверх.")]public float MinPitch=-20;
        [Range(5,80),Tooltip("Верхний предел вертикального вращения: взгляд сверху вниз.")]public float MaxPitch=65;
        [Range(0,3),Tooltip("Насколько камера приближается во время подготовки сильного удара, м.")]public float ChargeZoomDistance=1.65f;
        [Range(.5f,12),Tooltip("Плавность приближения камеры при замахе; больше — быстрее.")]public float ChargeZoomInSpeed=6;
        [Range(4,35),Tooltip("Скорость возврата камеры при отпускании ЛКМ; больше — быстрее.")]public float ChargeZoomOutSpeed=26;
        public float ClampPitch(float value)=>Mathf.Clamp(value,Mathf.Clamp(MinPitch,-60,0),Mathf.Clamp(MaxPitch,5,80));
    }
    [Serializable] public sealed class SahurAnimationTuning {
        [Range(60,220),Tooltip("Ширина одноручного взмаха обычной атаки, градусы.")]public float NormalArcDegrees=150;
        [Range(80,240),Tooltip("Ширина двуручного взмаха сильной атаки, градусы.")]public float HeavyArcDegrees=170;
        [Range(0,55),Tooltip("Поворот корпуса во время замаха, градусы.")]public float TorsoTwistDegrees=24;
        [Range(.3f,1.5f),Tooltip("Высота подготовки двуручного удара; визуальный множитель.")]public float ChargeLift=1;
        [Range(.5f,1.5f),Tooltip("Выразительность движения рук; не меняет игровую дальность попадания.")]public float SwingStretch=1;
    }
    [Serializable] public sealed class OrcaladonTuning {
        public const float DefaultModelHeight=2.6f;
        [Min(.5f),Tooltip("Высота Оркаладона в нейтральной позе, м. Базовый размер 2,6 м; дополнительные множители размера моделей сохраняются. Высота капсулы следует этому значению, но не бывает меньше диаметра тела.")]public float ModelHeight=DefaultModelHeight;
        [Min(1),Tooltip("Начиная с этой волны Orcaladon выходит из океана. Первое появление гарантировано.")]public int FirstWave=3;
        [Range(0,.6f),Tooltip("Доля Orcaladon среди случайных появлений после открытия вида.")]public float SpawnChance=.14f;
        [Min(.5f),Tooltip("Радиус тела при столкновении и атаке рывком, м.")]public float CollisionRadius=1.15f;
        [Min(1),Tooltip("Минимальная дистанция для начала разгона, м.")]public float ChargeMinDistance=5;
        [Min(1),Tooltip("Максимальная дистанция для начала разгона, м.")]public float ChargeMaxDistance=17;
        [Min(.15f),Tooltip("Остановка и предупреждение перед длинным рывком, с.")]public float ChargeWindup=.85f;
        [Min(1),Tooltip("Скорость длинного рывка, м/с.")]public float ChargeSpeed=15;
        [Min(.1f),Tooltip("Время движения в рывке, с.")]public float ChargeDuration=1.1f;
        [Min(0),Tooltip("Урон при одном столкновении во время рывка.")]public float ChargeDamage=30;
        [Min(0),Tooltip("Скорость отбрасывания игрока рывком, м/с.")]public float ChargeKnockback=12;
        [Min(.1f),Tooltip("Независимая перезарядка рывка с начала замаха, с.")]public float ChargeCooldown=4;
        [Min(.5f),Tooltip("Круговой радиус удара двумя руками по земле, м. Эффективный минимум — радиус тела + 0.55 м, чтобы удар доставал игрока у корпуса.")]public float SlamRange=3.8f;
        [Min(.15f),Tooltip("Предупреждение и подъём рук перед ударом по земле, с.")]public float SlamWindup=.85f;
        [Min(0),Tooltip("Урон кругового удара по земле.")]public float SlamDamage=30;
        [Min(0),Tooltip("Скорость сильного отбрасывания игрока ударом по земле, м/с.")]public float SlamKnockback=17;
        [Min(.1f),Tooltip("Независимая перезарядка удара по земле с начала замаха, с.")]public float SlamCooldown=4;
        [Min(.1f),Tooltip("Восстановление после каждой атаки, с.")]public float Recovery=.65f;
        [Min(0),Tooltip("Небольшой толчок живого Orcaladon сильной битой; кувырок не включается.")]public float HeavyPushSpeed=2.5f;
        [Range(0,.5f),Tooltip("Короткая остановка после сильного попадания, с.")]public float HitStagger=.1f;
    }
    [Serializable] public sealed class PlayerTuning {
        [Header("Начальные характеристики")]
        [Min(1)]public float Damage=24;
        [Min(.12f)]public float AttackInterval=.65f;
        [Min(1)]public float MaxHealth=100;
        [Min(.1f)]public float MoveSpeed=6;
        [Min(.5f)]public float Range=3.2f;
        [Range(0,1)]public float CritChance=.05f;
        [Header("Передвижение и камера")]
        public bool CameraLocked=true;
        [HideInInspector,Min(.1f)]public float CameraDistance=9.5f;
        [HideInInspector,Range(-179,179)]public float CameraPitch=38;
        [Min(.1f)]public float TurnSpeed=16;
        [Min(1)]public float SprintMultiplier=1.35f;
        [Min(.1f)]public float DashSpeed=20;
        [Min(.05f)]public float DashDuration=.18f;
        [Min(.1f)]public float DashCooldown=3;
    }
    [Serializable] public sealed class CombatTuning {
        [Range(20,180)]public float ArcDegrees=130;
        [Min(0)]public float InnerOmniRadius=.8f;
        [Min(0)]public float Knockback=4.5f;
        [Range(0,5)]public float KnockbackMultiplier=2;
        [Range(.15f,.6f)]public float SwingDuration=.32f;
        [Range(0,.2f)]public float ImpactDelay=.09f;
        [Range(0,.35f),Tooltip("Удержание до начала замаха и приближения камеры.")]public float HeavyHoldDelay=.16f;
        [Min(.2f)]public float HeavyChargeSeconds=.6f;
        [Range(0,.25f),Tooltip("Короткий буфер отпущенного удара перед окончанием восстановления, с. Сбрасывается на паузе/захвате.")]public float InputBufferSeconds=.16f;
        [Min(1)]public float StrongDamageMultiplier=2.5f;
        [Min(.1f)]public float StrongCooldownSeconds=10;
        [Range(1,3)]public float HeavyDamageMultiplier=1.35f;
        [Min(1)]public float HeavyCooldownMultiplier=1.4f;
        [Range(.03f,.5f)]public float HitFlashDuration=.16f;
        [Range(0,.65f)]public float HitFlashStrength=.25f;
        public bool ShowAttackRange=true;
    }
    [Serializable]public sealed class OctopusTuning {
        [Range(0,.5f)]public float SpawnChance=.18f;
        [Min(1)]public int FirstWave=2;
        [Min(4)]public float AimDistance=15;
        [Min(.3f)]public float AimSeconds=1.1f;
        [Min(.4f)]public float JumpSeconds=1.2f;
        [Min(1)]public float JumpHeight=7;
        [Min(.5f)]public float LandingRadius=1.3f;
        [Min(1)]public int EscapeClicks=12;
        [Min(1)]public float RetreatSpeed=6;
    }
    [Serializable]public sealed class StaminaTuning {
        [Min(1)]public float Maximum=100;
        [Min(.1f)]public float DrainPerSecond=25,RestorePerSecond=20;
        [Min(0)]public float RestoreDelay=.7f;
        [Min(1)]public float RestartThreshold=15;
    }
    [Serializable] public sealed class WaveTuning {
        [Min(10)]public float Duration=60;
        [Min(1)]public int MaxDesktop=64,MaxMobile=32;
        [Min(0)]public float Rest=8;
        [Min(.5f)]public float SlowInterval=4.5f;
        [Min(.15f)]public float PeakInterval=.65f;
        [Min(0)]public float InitialDelay=2;
        [Min(1)]public int EdgeAliveLimit=10,PeakAliveLimit=24;
        [Min(0)]public int ExtraAlivePerWave=2;
    }
    [Serializable] public sealed class BodyTuning {
        [Min(.3f)]public float TumbleSeconds=1.8f;
        [Min(1)]public float CorpseSeconds=7;
        [Min(1)]public float DeathBodyLifetime=4;
        [Min(1)]public float LaunchSpeed=11;
        [Min(0)]public float UpSpeed=3,Spin=12;
        [Range(0,1)]public float ChainPush=.55f;
        [Min(1)]public int MaxCorpsesPC=18,MaxCorpsesMobile=8;
    }
    [Serializable] public sealed class SpawnTuning {
        [Min(0)]public float InitialDelay=7;
        [Tooltip("Seconds of run on X; seconds between individual spawns on Y.")]
        public AnimationCurve Interval=new AnimationCurve(new Keyframe(0,5),new Keyframe(60,4),new Keyframe(180,2.6f),new Keyframe(300,1.7f),new Keyframe(600,.85f));
        [Tooltip("Seconds of run on X; soft maximum of ordinary enemies on Y. Bosses use reserved slots.")]
        public AnimationCurve AliveLimit=new AnimationCurve(new Keyframe(0,5),new Keyframe(60,8),new Keyframe(180,15),new Keyframe(300,25),new Keyframe(600,45));
        [Min(1)]public int MaxDesktop=100;
        [Min(1)]public int MaxMobile=50;
        [Min(0)]public float FastUnlock=60,TankUnlock=100;
        [Range(0,1)]public float FastChance=.22f,TankChance=.18f;
        [Min(0)]public float DifficultyPerMinute=.18f;
        [Min(23)]public float SpawnRadius=28;
    }
    [Serializable] public sealed class ExplorationTuning {
        [Min(1)]public float DetectionRadius=12;
        [Min(2)]public float LoseInterestRadius=20;
        [Min(3)]public float LeashDistance=25;
        [Min(0)]public float WanderRadius=6;
        [Min(0)]public float WanderSpeed=.8f;
        [Min(.1f)]public float IdleMin=1.5f,IdleMax=4;
        [Min(3)]public float SpawnMinDistance=14,SpawnMaxDistance=27;
        [Min(.5f)]public float SpawnIntervalMin=3,SpawnIntervalMax=6;
        [Min(1)]public int ActiveZoneLimit=10,RetainedZoneLimit=8;
        [Min(1)]public int MaxDesktop=80,MaxMobile=40;
        [Min(0)]public int ZoneEntryPopulation=4;
        [Min(0)]public float DifficultyPerZone=.35f;
    }
    [Serializable] public sealed class EnemyTuning {
        [Min(.1f),Tooltip("Размер модели этого вида врага; применяется вместе с общим размером врагов.")]
        public float ModelScale=1;
        [Min(1)]public float Health=48;
        [Min(.1f)]public float Speed=3.1f;
        [Min(0)]public float Damage=8;
        [Min(.5f)]public float AttackRange=1.8f;
        [Min(.15f)]public float MeleeWindup=.65f;
        [Min(.1f)]public float Recovery=1.1f;
        [Header("Атака рывком")]
        public bool CanCharge;
        [Min(1)]public float ChargeMinDistance=4,ChargeMaxDistance=10;
        [Min(.25f)]public float ChargeWindup=1.05f;
        [Min(1)]public float ChargeSpeed=14;
        [Min(.1f)]public float ChargeDuration=.5f;
        [Min(.5f)]public float ChargeCooldown=7;
        [Header("Получение урона и награда")]
        [Min(.1f)]public float KnockbackResistance=1;
        [Range(0,.5f)]public float HitStagger=.16f;
        [Min(0)]public int Experience=9;
    }
    [Serializable] public sealed class ProgressionTuning {
        [Min(1)]public int FirstLevelXp=54;
        [Min(0)]public float XpLinearGrowth=25;
        [Min(0)]public float XpQuadraticGrowth=8;
        [Tooltip("Applies to every selected upgrade, including existing editable catalog assets.")]
        [Range(.25f,3)]public float UpgradePowerMultiplier=1.5f;
    }
    [Serializable] public sealed class BossTuning {
        [Min(30)]public float MiniInterval=120,KingInterval=300;
        [Min(1)]public float WarningLead=12;
    }
    [Serializable] public sealed class OceanTuning {
        public Color DeepColor=new Color(.015f,.49f,.73f);
        public Color ShallowColor=new Color(.04f,.83f,.78f);
        [Range(0,2)]public float WaveSpeed=.6f;
        [Range(.05f,2)]public float WaveScale=.45f;
        [Range(0,.5f)]public float WaveStrength=.12f;
        [Range(0,3),Tooltip("Высота объёмной зыби. У кромки берега волны плавно затухают.")]public float SwellHeight=.7f;
        [Range(.5f,2),Tooltip("Длина объёмных волн; больше — длиннее и спокойнее зыбь.")]public float SwellLength=1;
        [Range(0,1),Tooltip("Горизонтальное заострение гребней. Не меняет физику острова.")]public float Choppiness=.45f;
        [Range(0,1),Tooltip("Отражение окружения по углу взгляда; без дополнительной камеры.")]public float ReflectionStrength=.8f;
        [Range(.3f,.98f),Tooltip("Гладкость отражения и солнечного блика.")]public float Smoothness=.82f;
        [Range(0,2),Tooltip("Количество прибрежной пены и белых гребней.")]public float FoamStrength=1;
    }
}
