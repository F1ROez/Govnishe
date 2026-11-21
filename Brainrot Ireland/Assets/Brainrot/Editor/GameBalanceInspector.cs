using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Brainrot.Editor
{
    /// <summary>Russian tuning UI without exposing obsolete wave and boss parameters.</summary>
    [CustomEditor(typeof(GameBalance))]
    public class GameBalanceInspector : UnityEditor.Editor
    {
        static readonly HashSet<string> Hidden = new HashSet<string> {
            "m_Script", "heroFeelVersion", "Spawning", "Bosses", "Fast", "Tank", "MiniBoss", "King", "Exploration", "Progression", "CorpseSeconds", "ChainPush", "HeavyDamageMultiplier", "HeavyCooldownMultiplier", "Lirili", "Patapim", "Cappuccino", "Crocodilo"
        };
        static readonly Dictionary<string, string> Labels = new Dictionary<string, string> {
            {"PoseBlendSeconds","Плавность переходов анимации босса, с"},
            {"SwellHeight","Высота объёмных волн, м"},{"SwellLength","Длина океанской зыби"},{"Choppiness","Острота гребней"},
            {"ReflectionStrength","Сила отражения неба"},{"Smoothness","Гладкость воды"},{"FoamStrength","Количество пены"},
            {"IslandBosses","Боссы каждой пятой волны"},{"Shark","Гигантский Тралалеро"},{"Size","Размер относительно обычного врага"},{"Windup","Основная подготовка атаки, с"},{"StunSeconds","Окно оглушения, с"},{"PhaseThreshold","Здоровье для второй фазы, доля"},{"HealthGrowth","Плавный рост здоровья каждые пять волн"},{"DamageGrowth","Плавный рост урона каждые пять волн"},{"ScalingCap","Потолок множителя здоровья"},{"ScalingStartWave","Волна первой встречи для расчёта роста"},{"ChargeSeconds","Длительность одного разбега, с"},{"ChargeLockSeconds","Фиксация направления до разбега, с"},{"ChargeDistance","Длина сегмента тарана, м"},{"ChargeWidth","Полуширина тарана, м"},{"BiteRange","Дальность укуса босса, м"},{"BiteWindup","Подготовка быстрого укуса, с"},{"FinalBiteWindup","Подготовка финального укуса, с"},{"StompRadius","Радиус волны от кроссовка, м"},{"ShockwaveSpeed","Скорость расширения ударной волны, м/с"},{"SpinSeconds","Длительность водоворота, с"},{"SpinRadius","Опасный радиус водоворота, м"},{"JumpWindup","Предупреждение приземления, с"},{"AreaRadius","Радиус основного удара по площади, м"},{"HazardRadius","Радиус щупальца и лужи, м"},{"HazardSeconds","Время существования лужи, с"},{"CaptureRange","Дальность захвата осьминога, м"},{"CaptureSeconds","Предельное удержание осьминогом, с"},{"MeleeRange","Дальность кулачной серии, м"},{"ComboWindup","Подготовка быстрого удара кулаком, с"},{"FinalWindup","Подготовка двойного удара, с"},{"GrabRange","Дальность захвата Оркаладона, м"},{"GrabSeconds","Удержание перед броском, с"},
            {"InputBufferSeconds","Буфер нажатия атаки, с"},{"Coins","Монеты за врагов"},{"SharkValue","Монеты за акулу"},{"OctopusValue","Монеты за осьминога"},{"OrcaladonValue","Монеты за Оркаладона"},{"Hearts","Сердечки осьминога"},{"Healing","Лечение"},{"Lifetime","Время ожидания подбора, с"},{"PickupRadius","Расстояние подбора, м"},{"MagnetRadius","Притяжение к игроку, м"},{"MovementEffects","Эффекты движения"},{"FootstepDustScale","Песок от шагов"},{"Feedback","Ощущение сильного удара и эффекты"},{"ChargeFovReduction","Приближение при замахе, градусы обзора"},{"ChargeInSeconds","Длительность плавного приближения, с"},{"ReleaseSeconds","Время возврата камеры после взмаха, с"},{"ImpactFovKick","Отдача камеры при попадании, градусы"},{"HitShake","Сила встряски при попадании"},{"HitShakeSeconds","Длительность встряски, с"},{"HitPosePauseSeconds","Остановка визуальной позы при попадании, с"},{"EffectsBudget","Максимум одновременных эффектов"},
            {"MaxSimultaneousMelee","Максимум одновременных подготовок укуса"},{"Crowd","Толпа врагов и предупреждения"},{"Enabled","Включено"},{"Padding","Зазор между врагами"},{"MaxCorrectionSpeed","Скорость раздвижения"},{"PlayerClearance","Зазор вокруг игрока"},{"Iterations","Проходов раздвижения"},{"MaxNeighbours","Максимум соседей"},{"MaxMeleeWarnings","Максимум предупреждений укуса"},
            {"ObstacleCollision","Камера избегает препятствий"},{"CollisionPadding","Отступ камеры от препятствия"},{"CollisionReturnSpeed","Плавность возврата камеры"},{"CollisionMask","Слои препятствий камеры"},
            {"SahurAnimation","Сахур: анимации биты"},{"NormalArcDegrees","Размах обычного одноручного удара"},{"HeavyArcDegrees","Размах сильного двуручного удара"},{"TorsoTwistDegrees","Поворот корпуса при замахе"},{"ChargeLift","Высота подготовки сильного удара"},{"SwingStretch","Выразительность движения рук"},
            {"ChargeZoomDistance","Приближение камеры при замахе, м"},{"ChargeZoomInSpeed","Скорость плавного приближения"},{"ChargeZoomOutSpeed","Скорость возврата камеры после удара"},
            {"Orcaladon","Оркаладон: разгон и удар по земле"},{"OrcaladonEnemy","Оркаладон: размер, здоровье и движение"},{"CollisionRadius","Радиус тела и столкновения рывка, м"},
            {"ChargeDamage","Урон длинного рывка"},{"ChargeKnockback","Отбрасывание игрока рывком"},{"SlamRange","Круговой радиус удара по земле, м"},{"SlamWindup","Подготовка удара по земле, с"},{"SlamDamage","Урон удара по земле"},{"SlamKnockback","Отбрасывание игрока ударом по земле"},{"SlamCooldown","Перезарядка удара по земле, с"},{"HeavyPushSpeed","Толчок Оркаладона сильной битой"},
            {"PlayerModelScale","Размер модели игрока"},{"EnemyModelScale","Общий размер моделей врагов"},{"ModelScale","Размер модели этого врага"},{"Camera","Камера от третьего лица"},{"Distance","Расстояние камеры"},{"ShoulderOffset","Смещение к правому плечу"},{"HeightAboveHead","Высота над головой"},{"InitialPitch","Начальный наклон камеры"},{"MinPitch","Предел взгляда вверх"},{"MaxPitch","Предел взгляда вниз"},{"Id","Идентификатор"},{"DisplayName","Название"},{"VisualStyle","Внешний вид"},{"BodyColor","Цвет модели"},{"VisualScale","Масштаб модели"},
            {"UseCustomStats","Собственные характеристики"},{"StartingStats","Характеристики персонажа"},{"Weapon","Оружие"},{"Abilities","Особые способности"},
            {"UseCustomTiming","Собственные настройки взмаха"},{"DamageMultiplier","Множитель урона"},{"RangeMultiplier","Множитель дальности"},{"AttackIntervalMultiplier","Множитель интервала атак"},
            {"Kind","Вид улучшения"},{"Title","Название"},{"Description","Описание"},{"Rarity","Редкость"},{"MaxRank","Максимальный ранг"},{"Amount","Базовая величина"},
            {"Octopus","Синий осьминог: прыжок и захват"},{"BlueOctopus","Характеристики синего осьминога"},{"SpawnChance","Доля среди случайных появлений"},{"FirstWave","Первая волна появления"},{"AimDistance","Дистанция начала прицеливания"},{"AimSeconds","Длительность прицеливания, с"},{"JumpSeconds","Длительность прыжка, с"},{"JumpHeight","Высота прыжка"},{"LandingRadius","Радиус попадания при приземлении"},{"EscapeClicks","Нажатий для освобождения"},{"RetreatSpeed","Скорость возвращения в воду"},
            {"Stamina","Выносливость"},{"Maximum","Максимум выносливости"},{"DrainPerSecond","Расход при беге за секунду"},{"RestorePerSecond","Восстановление за секунду"},{"RestoreDelay","Задержка восстановления"},{"RestartThreshold","Выносливость для повторного бега"},{"DeathBodyLifetime","Время жизни тела погибшего, с"},
            {"Waves","Волны врагов"},{"Bodies","Физика и тела"},
            {"StrongDamageMultiplier","Множитель урона сильного удара"},{"StrongCooldownSeconds","Перезарядка сильного удара, с"},
            {"HeavyHoldDelay","Задержка перед зарядом сильного удара, с"},{"HeavyChargeSeconds","Заряд сильной атаки, с"},{"HeavyDamageMultiplier","Множитель урона сильной атаки"},{"HeavyCooldownMultiplier","Перезарядка сильной атаки"},
            {"Duration","Длительность волны, с"},{"Rest","Передышка между волнами, с"},{"SlowInterval","Интервал появления по краям волны, с"},{"PeakInterval","Интервал на пике волны, с"},{"InitialDelay","Задержка первого появления, с"},
            {"EdgeAliveLimit","Лимит живых врагов по краям"},{"PeakAliveLimit","Лимит на пике"},{"ExtraAlivePerWave","Прибавка лимита каждой волны"},
            {"TumbleSeconds","Время кувырка живого врага, с"},{"CorpseSeconds","Время сохранения тела, с"},{"LaunchSpeed","Скорость отбрасывания"},{"UpSpeed","Подброс вверх"},{"Spin","Сила вращения"},{"ChainPush","Передача толчка другим врагам"},{"MaxCorpsesPC","Максимум тел на ПК"},{"MaxCorpsesMobile","Максимум тел на телефоне"},
            {"Player","Игрок: начальные характеристики и управление"},
            {"Combat","Боевая система и обратная связь"},
            {"Boomerang","Бита-бумеранг"},{"Intermission","Лавка между волнами"},
            {"Exploration","Исследование острова и появление врагов"},
            {"Progression","Опыт и улучшения"}, {"Ocean","Океан"},
            {"Normal","Тралалеро Тралала — стартовый пляж"},
            {"Lirili","Лирили Ларила — луга"},
            {"Patapim","Брр Брр Патапим — лес"},
            {"Cappuccino","Капучино Ассасино — макаронные руины"},
            {"Crocodilo","Бомбардиро Крокодило — болото"},
            {"Damage","Урон"}, {"AttackInterval","Интервал ударов, с"},
            {"MaxHealth","Максимум здоровья"}, {"MoveSpeed","Скорость движения"},
            {"Range","Дальность удара"}, {"CritChance","Вероятность критического удара"},
            {"CameraLocked","Поворот по камере по умолчанию"}, {"CameraDistance","Расстояние до камеры"},
            {"CameraPitch","Наклон камеры"}, {"TurnSpeed","Скорость поворота"},
            {"SprintMultiplier","Множитель скорости бега"}, {"DashSpeed","Скорость рывка"},
            {"DashDuration","Длительность рывка, с"}, {"DashCooldown","Перезарядка рывка, с"},
            {"ArcDegrees","Угол сектора атаки"}, {"InnerOmniRadius","Ближний круг попадания"},
            {"Knockback","Базовая сила отбрасывания"}, {"KnockbackMultiplier","Множитель отбрасывания"},
            {"SwingDuration","Длительность взмаха, с"}, {"ImpactDelay","Задержка попадания, с"},
            {"HitFlashDuration","Длительность красной подсветки, с"},
            {"HitFlashStrength","Яркость красной подсветки"}, {"ShowAttackRange","Показывать дальность атаки"},
            {"DetectionRadius","Радиус обнаружения игрока"}, {"LoseInterestRadius","Дистанция потери интереса"},
            {"LeashDistance","Максимальное удаление от места появления"},
            {"WanderRadius","Радиус прогулки"}, {"WanderSpeed","Скорость прогулки"},
            {"IdleMin","Минимальная пауза в покое, с"}, {"IdleMax","Максимальная пауза в покое, с"},
            {"SpawnMinDistance","Минимальная дистанция появления от игрока"},
            {"SpawnMaxDistance","Максимальная дистанция появления от игрока"},
            {"SpawnIntervalMin","Минимальный интервал появления, с"},
            {"SpawnIntervalMax","Максимальный интервал появления, с"},
            {"ActiveZoneLimit","Лимит врагов в текущей зоне"},
            {"RetainedZoneLimit","Лимит сохраняемых врагов в покинутой зоне"},
            {"ZoneEntryPopulation","Начальное население при входе в зону"},
            {"DifficultyPerZone","Прибавка сложности следующей зоны"},
            {"MaxDesktop","Общий лимит врагов на ПК"}, {"MaxMobile","Общий лимит врагов на телефоне"},
            {"Health","Здоровье"}, {"Speed","Скорость преследования"},
            {"AttackRange","Дальность ближней атаки"}, {"MeleeWindup","Подготовка ближней атаки, с"},
            {"Recovery","Восстановление после атаки, с"}, {"CanCharge","Разрешить атаку рывком"},
            {"ChargeMinDistance","Минимальная дистанция для атаки рывком"},
            {"ChargeMaxDistance","Максимальная дистанция для атаки рывком"},
            {"ChargeWindup","Подготовка атаки рывком, с"}, {"ChargeSpeed","Скорость атаки рывком"},
            {"ChargeDuration","Длительность атаки рывком, с"}, {"ChargeCooldown","Перезарядка атаки рывком, с"},
            {"KnockbackResistance","Сопротивление отбрасыванию"}, {"HitStagger","Оглушение при попадании, с"},
            {"Experience","Награда опыта"}, {"FirstLevelXp","Опыт для первого повышения уровня"},
            {"XpLinearGrowth","Линейный рост цены уровня"}, {"XpQuadraticGrowth","Квадратичный рост цены уровня"},
            {"UpgradePowerMultiplier","Множитель силы улучшений"},
            {"DeepColor","Цвет глубокой воды"}, {"ShallowColor","Цвет мелководья"},
            {"WaveSpeed","Скорость волн воды"}, {"WaveScale","Масштаб волн воды"}, {"WaveStrength","Контраст волн воды"}
        };

        static readonly Dictionary<string, string> Tips = new Dictionary<string, string> {
            {"Exploration","Враги появляются только в зоне игрока. За пределами обнаружения они стоят или гуляют рядом с местом появления."},
            {"DetectionRadius","В этом радиусе враг своей зоны замечает игрока и начинает преследование."},
            {"LoseInterestRadius","При удалении игрока дальше этого значения враг возвращается к спокойному поведению."},
            {"LeashDistance","Ограничивает удаление врага от его собственного места появления."},
            {"SpawnIntervalMin","Интервал между появлениями выбирается случайно в указанном диапазоне."},
            {"ActiveZoneLimit","Мягкий предел населения текущей локации; новые враги не появляются при достижении лимита."},
            {"ZoneEntryPopulation","При входе зона заселяется до указанного количества вдали от игрока."},
            {"KnockbackMultiplier","Усиливает отбрасывание без потери ранее настроенного базового значения."},
            {"ImpactDelay","Попадание рассчитывается после начала видимого взмаха биты."},
            {"UpgradePowerMultiplier","Множитель применяется и к ранее созданным редактируемым улучшениям."},
            {"CameraLocked","Пользовательское переключение в игре имеет приоритет над этим значением."}
        };

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var property = serializedObject.GetIterator();
            bool enter = true;
            while (property.NextVisible(enter))
            {
                enter = false;
                if (Hidden.Contains(property.name)) continue;
                DrawProperty(property);
            }
            serializedObject.ApplyModifiedProperties();
        }

        GUIContent Label(SerializedProperty property)
        {
            string title;
            if (!Labels.TryGetValue(property.name, out title)) title = property.displayName;
            if(property.propertyPath=="IslandBosses.Octopus")title="Гигантский Блуберрини Октопусини";
            if(property.propertyPath=="IslandBosses.Orcaladon")title="Гигантский Оркаладон";
            if(property.propertyPath=="Camera.CollisionRadius")title="Радиус проверки камеры, м";
            string tooltip;
            if (!Tips.TryGetValue(property.name, out tooltip)){
                var field=FindField(property);
                var tip=field!=null?Attribute.GetCustomAttribute(field,typeof(TooltipAttribute)) as TooltipAttribute:null;
                tooltip=tip!=null?tip.tooltip:"";
            }
            return new GUIContent(title, tooltip);
        }

        void DrawProperty(SerializedProperty property)
        {
            if (Hidden.Contains(property.name)) return;
            // The skill section owns Orcaladon attacks; do not show unused ordinary-shark attack fields.
            if(property.propertyPath.StartsWith("OrcaladonEnemy.",StringComparison.Ordinal)&&property.name!="Health"&&property.name!="Speed"&&property.name!="ModelScale")return;
            var label = Label(property);
            if (property.propertyType == SerializedPropertyType.Generic && !property.isArray)
            {
                EditorGUILayout.Space(3);
                var foldoutStyle = new GUIStyle(EditorStyles.foldout) { wordWrap = true, fixedHeight = 0 };
                float available = Mathf.Max(120, EditorGUIUtility.currentViewWidth - 44 - EditorGUI.indentLevel * 15);
                float height = Mathf.Max(EditorGUIUtility.singleLineHeight, foldoutStyle.CalcHeight(label, available));
                var foldoutRect = EditorGUILayout.GetControlRect(false, height);
                property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, label, true, foldoutStyle);
                if (!property.isExpanded) return;
                EditorGUI.indentLevel++;
                var child = property.Copy();
                var end = child.GetEndProperty();
                bool enter = true;
                while (child.NextVisible(enter) && !SerializedProperty.EqualContents(child, end))
                {
                    enter = false;
                    DrawProperty(child);
                }
                EditorGUI.indentLevel--;
                return;
            }
            // Draw primitive fields directly to keep source Header/Tooltip attributes from showing English.
            // Limits are retained from the same field metadata used by Unity's standard inspector.
            FieldInfo field = FindField(property);
            var range = field != null ? Attribute.GetCustomAttribute(field, typeof(RangeAttribute)) as RangeAttribute : null;
            var min = field != null ? Attribute.GetCustomAttribute(field, typeof(MinAttribute)) as MinAttribute : null;
            // Place the full Russian label above its editor. Long text cannot steal slider width.
            EditorGUILayout.LabelField(label, EditorStyles.wordWrappedLabel,
                GUILayout.MinHeight(EditorStyles.wordWrappedLabel.CalcHeight(label,
                    Mathf.Max(120, EditorGUIUtility.currentViewWidth - 48 - EditorGUI.indentLevel * 15))));
            var fieldLabel = GUIContent.none;
            switch (property.propertyType)
            {
                case SerializedPropertyType.Float:
                    float value = range != null ? EditorGUILayout.Slider(fieldLabel, property.floatValue, range.min, range.max) : EditorGUILayout.FloatField(fieldLabel, property.floatValue);
                    property.floatValue = min != null ? Mathf.Max(min.min, value) : value;
                    break;
                case SerializedPropertyType.Integer:
                    int integer = range != null ? EditorGUILayout.IntSlider(fieldLabel, property.intValue, Mathf.CeilToInt(range.min), Mathf.FloorToInt(range.max)) : EditorGUILayout.IntField(fieldLabel, property.intValue);
                    property.intValue = min != null ? Mathf.Max(Mathf.CeilToInt(min.min), integer) : integer;
                    break;
                case SerializedPropertyType.Boolean: property.boolValue = EditorGUILayout.Toggle(fieldLabel, property.boolValue); break;
                case SerializedPropertyType.Color: property.colorValue = EditorGUILayout.ColorField(fieldLabel, property.colorValue); break;
                default: EditorGUILayout.PropertyField(property, fieldLabel, true); break;
            }
        }

        FieldInfo FindField(SerializedProperty property)
        {
            Type type = serializedObject.targetObject.GetType();
            FieldInfo field = null;
            foreach (string name in property.propertyPath.Split('.'))
            {
                field = type.GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field == null) return null;
                type = field.FieldType;
            }
            return field;
        }
    }
}
