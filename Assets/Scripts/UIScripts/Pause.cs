using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Pause : MonoBehaviour
{
    [SerializeField] Casting casting;
    public Location location;

    public List<Enemy> enemies;
    public List<Spawner> spawners;
    public List<Spell> spells;

    public void PauseGame(bool pause)
    {
        if (location != null)
        {
            location.Pause = pause;
        }

        if (casting != null)
        {
            casting.Pause = pause;
        }

        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i] == null)
            {
                enemies.RemoveAt(i);
                continue;
            }

            enemies[i].Pause = pause;
        }
        for (int i = spawners.Count - 1; i >= 0; i--)
        {
            if (spawners[i] == null)
            {
                spawners.RemoveAt(i);
                continue;
            }

            spawners[i].Pause = pause;
        }
        for (int i = spells.Count - 1; i >= 0; i--)
        {
            if (spells[i] == null)
            {
                spells.RemoveAt(i);
                continue;
            }

            spells[i].Pause = pause;
        }

        YandexAds.SetGameplay(!pause && YandexAds.RunArmed && location != null);
    }

    public IEnumerator PauseDead(float Seconds)
    {
        PauseGame(true);
        yield return new WaitForSeconds(Seconds);
        PauseGame(false);
        StopCoroutine(PauseDead(Seconds));
    }
}