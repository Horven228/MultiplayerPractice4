using FishNet.Object;
using TMPro;
using UnityEngine;

public class PlayerView : NetworkBehaviour
{
    [Header("UI Text References")]
    [SerializeField] private TMP_Text _nicknameText;
    [SerializeField] private TMP_Text _hpText;
    [SerializeField] private TMP_Text _ammoText;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _respawnTimerText;

    public override void OnStartNetwork()
    {
        if (_respawnTimerText != null)
            _respawnTimerText.gameObject.SetActive(false);
    }

    public void UpdateHPUI(int hp) { if (_hpText) _hpText.text = $"HP: {hp}"; }
    public void UpdateNicknameUI(string name) { if (_nicknameText) _nicknameText.text = name; }
    public void UpdateAmmoUI(int ammo) { if (_ammoText) _ammoText.text = $"Ammo: {ammo}"; }
    public void UpdateScoreUI(int score) { if (_scoreText) _scoreText.text = $"Score: {score}"; }

    // Переключает видимость HP, Ника и патронов над головой
    public void ToggleOverheadUI(bool isVisible)
    {
        if (_nicknameText != null) _nicknameText.gameObject.SetActive(isVisible);
        if (_hpText != null) _hpText.gameObject.SetActive(isVisible);
        if (_ammoText != null) _ammoText.gameObject.SetActive(isVisible);
        if (_scoreText != null) _scoreText.gameObject.SetActive(isVisible);
    }

    public void UpdateRespawnTimer(float time, bool isAlive)
    {
        if (_respawnTimerText == null) return;

        // Показываем таймер смерти только владельцу
        if (!isAlive && base.IsOwner && time > 0.1f)
        {
            _respawnTimerText.gameObject.SetActive(true);
            _respawnTimerText.text = Mathf.CeilToInt(time).ToString();
        }
        else
        {
            _respawnTimerText.gameObject.SetActive(false);
        }
    }
}