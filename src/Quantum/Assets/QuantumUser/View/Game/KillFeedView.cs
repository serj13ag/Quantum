using System.Collections.Generic;
using Quantum;
using UnityEngine;

namespace QuantumUser.View.Game
{
    public class KillFeedView : MonoBehaviour
    {
        [SerializeField] private GameViewContext _context;

        [SerializeField] private KillFeedItem _itemPrefab;
        [SerializeField] private Transform _container;

        private void OnEnable()
        {
            QuantumEvent.Subscribe<EventPlayerKilled>(this, OnPlayerKilled);
        }

        private void OnPlayerKilled(EventPlayerKilled e)
        {
            var item = Instantiate(_itemPrefab, _container);

            var killerNickname = GetPlayerNickname(e.Game.Frames.Predicted, e.Killer);
            var victimNickname = GetPlayerNickname(e.Game.Frames.Predicted, e.Victim);
            item.Initialize(killerNickname, victimNickname);
        }

        private string GetPlayerNickname(Frame frame, EntityRef entityRef)
        {
            var killerLink = frame.Get<PlayerLink>(entityRef);
            return _context.Nicknames.GetValueOrDefault(killerLink.PlayerRef, "Unknown");
        }
    }
}