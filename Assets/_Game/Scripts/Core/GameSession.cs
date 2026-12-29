using UnityEngine;

namespace Coop
{
    [RequireComponent(typeof(LocalParty), typeof(TrainingCombat))]
    public sealed class GameSession : MonoBehaviour
    {
        public LocalParty Party { get; private set; }
        public TrainingCombat Combat { get; private set; }
        public RoundPhase Phase { get; private set; }
        public bool Paused => manualPause || Party.MissingIndex >= 0;
        public bool CanJoin => Phase == RoundPhase.Lobby && !Paused;
        public bool CanMove => !Paused && (Phase == RoundPhase.Lobby || Phase == RoundPhase.Fighting);

        private bool manualPause;
        private Vector3 guardStart;

        private void Awake()
        {
            Party = GetComponent<LocalParty>();
            Combat = GetComponent<TrainingCombat>();
            guardStart = Combat.Guard.position;
            Combat.Guard.gameObject.SetActive(false);
            Combat.Swung += ShowAttack;
        }

        private void OnDestroy() => Combat.Swung -= ShowAttack;

        private static void ShowAttack(Novice player) => player.GetComponent<FighterView>().Swing();

        public void TogglePause()
        {
            if (Party.MissingIndex < 0 && (Phase == RoundPhase.Lobby || Phase == RoundPhase.Fighting))
                manualPause = !manualPause;
        }

        public void Ready()
        {
            if (Paused || Phase == RoundPhase.Fighting || Party.Players.Count == 0)
                return;

            Party.ResetPositions();
            foreach (var player in Party.Players)
                player.GetComponent<FighterView>().ResetEffects();
            Combat.Guard.position = guardStart;
            Combat.Guard.gameObject.SetActive(true);
            Combat.Guard.GetComponent<FighterView>().ResetEffects();
            Combat.Begin(Party.Players);
            Phase = RoundPhase.Fighting;
        }

        public void Leave()
        {
            manualPause = false;
            Phase = RoundPhase.Lobby;
            Combat.ResetLobby();
            Combat.Guard.gameObject.SetActive(false);
            Party.ClearParty();
        }

        private void FixedUpdate()
        {
            if (Phase == RoundPhase.Fighting && !Paused)
                Phase = Combat.Tick(Time.fixedDeltaTime);
        }
    }
}
