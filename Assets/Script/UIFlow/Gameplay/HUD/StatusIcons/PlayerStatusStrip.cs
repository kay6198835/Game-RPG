using System;
using System.Collections.Generic;
using UnityEngine;

namespace UIFlow
{
    /// <summary>Player HUD adapter: feeds StatusIconStrip from IPlayerDataProvider. Never touches the player object.</summary>
    [RequireComponent(typeof(StatusIconStrip))]
    public class PlayerStatusStrip : MonoBehaviour
    {
        private StatusIconStrip _strip;
        private IPlayerDataProvider _provider;
        private Func<List<StatusIconData>, int> _source;
        private Action<StatusChangeKind, StatusIconData> _handler;

        private void Awake()
        {
            _strip = GetComponent<StatusIconStrip>();
            _provider = UIServices.Player;
            _source = _provider.GetStatuses;
            _handler = _strip.HandleChange;
        }

        private void OnEnable()
        {
            _provider.StatusesChanged += _handler;
            _strip.SetSource(_source);
            _strip.MarkDirty();
        }

        private void OnDisable()
        {
            _provider.StatusesChanged -= _handler;
            _strip.ResetAll();
        }
    }
}
