using Powerfish.EntitySystem._Player.Data;
using Powerfish.LevelManagement;
using Powerfish.StateMachineSystem;
using Powerfish.StateMachineSystem.States.Data;
using UnityEngine;

namespace Powerfish.EntitySystem._Player
{
    public class _Player : Entity
    {
        public static _Player Instance { get; private set; }

        #region Properties
        [Header("Player Properties")]
        [field: SerializeField]
        private int level = 1;
        public int Level
        {
            get => level;
            private set
            {
                level = Mathf.Clamp(value, 1, MAX_LEVEL);
                Debug.Log($"Player level up");
                OnLevelUp?.Invoke();
            }
        }


        [field: SerializeField]
        private int totalXP = 0;
        public int TotalXP
        {
            get => totalXP;
            private set
            {
                totalXP = Mathf.Max(0, value);
                OnXPGained?.Invoke();
            }
        }

        [field: SerializeField]
        private int totalGold = 5;
        public int TotalGold
        {
            get => totalGold;
            set
            {
                totalGold = Mathf.Max(0, value);
                OnGoldChanged?.Invoke();
            }
        }
        #endregion

        #region Events
        public event System.Action OnXPGained;
        public event System.Action OnLevelUp;
        public event System.Action OnGoldChanged;
        #endregion

        #region Constants
        public const int MAX_LEVEL = 10;
        public const int MAX_XP = 366;
        public const int XP_PER_PURCHASE = 4;
        public const int XP_PER_WAVE = 2;
        public const int GOLD_PER_WAVE = 5;
        public const int XP_PURCHASE_COST = 4;

        public readonly int[] extraGoldIncomeThresholds = new int[] { 10, 20, 30, 40, 50 };

        // XP required to reach each level from the previous level
        public readonly int[] xpRequiredPerLevel = new int[] { 0, 0, 2 , 6, 10, 20, 36, 48, 76, 84, 84 };

        // Total cumulative XP required to reach each level
        public readonly int[] totalXPThresholds = new int[] { 0, 0, 2, 8, 18, 38, 74, 122, 198, 282, 366 };
        #endregion

        #region States
        public Player_IdleState IdleState { get; private set; }
        public Player_MoveState MoveState { get; private set; }
        #endregion

        #region State Datas
        [field: Header("State Datas")]
        [field: SerializeField] public D_IdleState IdleStateData { get; private set; }
        [field: SerializeField] public D_MoveState MoveStateData { get; private set; }
        #endregion

        private bool isSubscribedForTheFirstTime = false;

        public PlayerInputHandler InputHandler { get; private set; }

        public new D_Player EntityData
        {
            get => base.EntityData as D_Player;
            protected set => base.EntityData = value;
        }

        protected override void OnEnable()
        {
            OnXPGained += CheckForLevelUp;

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStatusChanged += HandleLevelStatusChanged;
            }
        }

        protected override void Awake()
        {
            base.Awake();

            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            Instance = this;

            InputHandler = GetComponent<PlayerInputHandler>();

            IdleState = new Player_IdleState(this, StateMachine, IdleStateData, "idle");
            MoveState = new Player_MoveState(this, StateMachine, MoveStateData, "move");
        }

        protected override void Start()
        {
            base.Start();

            StateMachine.Initialize(IdleState);
        }


        #region Public Methods
        /// <summary>
        /// Attempts to purchase XP with gold. Returns true if successful.
        /// </summary>
        public bool BuyXP()
        {
            if (!CanBuyXP())
                return false;

            TotalXP += XP_PER_PURCHASE;

            TotalGold -= XP_PURCHASE_COST;

            return true;
        }

        /// <summary>
        /// Checks if the player can afford to buy XP.
        /// </summary>
        public bool CanBuyXP()
        {
            return TotalGold >= XP_PURCHASE_COST && Level < MAX_LEVEL;
        }


        /// <summary>
        /// Gets the progress percentage towards the next level (0.0 to 1.0).
        /// </summary>
        public float GetLevelProgress()
        {
            if (Level >= MAX_LEVEL)
                return 1.0f;

            if (Level <= 1)
                return (float)TotalXP / totalXPThresholds[1];

            int currentLevelXP = TotalXP - totalXPThresholds[Level - 1];
            int xpNeededForThisLevel = totalXPThresholds[Level] - totalXPThresholds[Level - 1];

            return Mathf.Clamp01((float)currentLevelXP / xpNeededForThisLevel);
        }

        /// <summary>
        /// Calculates bonus gold when crossing income thresholds.
        /// </summary>
        public int CalculateBonusGold(int goldBefore)
        {
            int bonusGold = 0;

            foreach (int threshold in extraGoldIncomeThresholds)
            {
                if (goldBefore >= threshold)
                {
                    bonusGold++;
                }
                else
                {
                    // Since thresholds are sorted, we can break early
                    break;
                }
            }

            return bonusGold;
        }


        #endregion

        #region Private Methods

        private void HandleLevelStatusChanged(LevelStates status)
        {
            if (status == LevelStates.WaitingForStart)
            {
                if (isSubscribedForTheFirstTime == false)
                {
                    isSubscribedForTheFirstTime = true;
                    return;
                }
                else
                {
                    GainXPAfterWave();
                    GainGoldAfterWave();
                }
            }
        }

        /// <summary>
        /// Awards experience points after completing a wave.
        /// </summary>
        private void GainXPAfterWave()
        {
            if (Level < MAX_LEVEL && Level >= 2)
            {
                TotalXP += XP_PER_WAVE;
            }
            else if (Level == 1)
            {
                Level++;
            }
        }

        /// <summary>
        /// Awards gold after completing a wave, with bonus gold for reaching thresholds.
        /// </summary>
        private void GainGoldAfterWave()
        {
            int bonusGold = CalculateBonusGold(TotalGold);
            if (bonusGold > 0)
            {
                TotalGold += bonusGold;
                Debug.Log($"Bonus gold awarded: {bonusGold}");
            }

            TotalGold += GOLD_PER_WAVE;

            // Calculate bonus gold for crossing thresholds

        }

        


        /// <summary>
        /// Checks if the player should level up and processes the level advancement.
        /// </summary>
        private void CheckForLevelUp()
        {
            if (Level >= MAX_LEVEL)
                return;

            // Validate array bounds
            if (Level >= totalXPThresholds.Length)
            {
                Debug.LogError($"Level {Level} exceeds totalXPThresholds array bounds!");
                return;
            }

            // Check if player has enough XP for next level
            if (TotalXP >= totalXPThresholds[Level])
            {
                Level++;

                Debug.Log($"Player leveled up! New level: {Level}");
                CheckForLevelUp();
                
            }
        }


        #endregion

        #region Context Menu Methods
        /// <summary>
        /// Test purposes
        /// </summary>
        [ContextMenu("Max Gold")]
        public void MaxGold()
        {
            TotalGold = 999;
        }
        #endregion

        private void OnDisable()
        {
            OnXPGained -= CheckForLevelUp;

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStatusChanged -= HandleLevelStatusChanged;
            }
        }
    }
}
