using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Coop
{
    [RequireComponent(typeof(PlayerInputManager))]
    public sealed class LocalParty : MonoBehaviour
    {
        [SerializeField] private Transform[] spawns;

        private readonly List<Novice> players = new(4);
        private GameSession session;
        private PlayerInputManager manager;
        private InputAction join;

        public IReadOnlyList<Novice> Players => players;
        public int MissingIndex => players.FindIndex(player => player.Input.devices.Count == 0);

        private void Awake()
        {
            session = GetComponent<GameSession>();
            manager = GetComponent<PlayerInputManager>();
            // Joining must see unpaired pads even after PlayerInput restricts its own actions.
            join = manager.joinAction.action.Clone();
            join.performed += OnJoin;
        }

        private void OnEnable() => join.Enable();
        private void OnDisable() => join.Disable();
        private void OnDestroy() => join.Dispose();

        private void OnJoin(InputAction.CallbackContext context)
        {
            if (!context.ReadValueAsButton() || context.control.device is not Gamepad pad ||
                PlayerInput.FindFirstPairedToDevice(pad) != null)
                return;

            int missing = MissingIndex;
            if (missing >= 0)
            {
                var input = players[missing].Input;
                // Forget the lost device so a later reconnect cannot take over this slot.
                input.user.UnpairDevices();
                input.SwitchCurrentControlScheme("Gamepad", pad);
                return;
            }

            if (!session.CanJoin || players.Count >= spawns.Length)
                return;

            var joined = manager.JoinPlayer(players.Count, controlScheme: "Gamepad", pairWithDevice: pad);
            if (joined == null)
                return;

            var novice = joined.GetComponent<Novice>();
            novice.Initialize(session, spawns[players.Count].position);
            players.Add(novice);
        }

        private void Update()
        {
            HandleMenu();
            if (session.Paused)
            {
                foreach (var player in players)
                    player.ClearRequests();
            }
        }

        private void HandleMenu()
        {
            bool pause = false;
            bool ready = false;
            foreach (var player in players)
            {
                var actions = player.Input.currentActionMap;
                if (session.CanJoin && actions["SwitchAppearance"].WasPerformedThisFrame())
                    player.GetComponent<FighterView>().SwitchAppearance();
                if (actions["Leave"].WasPerformedThisFrame() && (session.Paused || session.Phase != RoundPhase.Fighting))
                {
                    session.Leave();
                    return;
                }
                pause |= actions["Pause"].WasPerformedThisFrame();
                ready |= actions["Ready"].WasPerformedThisFrame();
            }

            if (pause)
            {
                session.TogglePause();
                foreach (var player in players)
                    player.ClearRequests();
            }
            else if (ready && session.Phase != RoundPhase.Fighting)
                session.Ready();
        }

        public void ResetPositions()
        {
            foreach (var player in players)
                player.ResetPosition(spawns[player.Index].position);
        }

        public void ClearParty()
        {
            foreach (var player in players)
            {
                player.gameObject.SetActive(false);
                Destroy(player.gameObject);
            }
            players.Clear();
        }
    }
}
