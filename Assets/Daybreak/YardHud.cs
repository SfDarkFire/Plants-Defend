using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Daybreak
{
    public sealed class YardHud : MonoBehaviour
    {
        public GameObject title, choices, play, pause, result;
        public Button start, deploy, back, resume, leave, retry, home;
        public Button[] options;
        public TMP_Text[] numbers;
        public GameObject[] cards;
        public TMP_Text[] cardLabels, prices;
        public Image[] borders, lines;
        public TMP_Text wave, energy, hint, warning, heading, stats, outcome, countdown;
        public Material free, blocked;
        public DayHud day;

        static readonly Color Ink = new Color32(18, 46, 49, 255);
        static readonly Color Gold = new Color32(255, 202, 71, 255);
        static readonly Color Mint = new Color32(157, 244, 140, 255);
        static readonly Color Coral = new Color32(255, 129, 100, 255);
        YardGame game;

        public void Bind(YardGame owner)
        {
            game = owner;
            if(day) { day.Bind(game,this); return; }
            start.onClick.AddListener(game.Choose);
            deploy.onClick.AddListener(game.Begin);
            back.onClick.AddListener(game.Menu);
            resume.onClick.AddListener(game.Resume);
            leave.onClick.AddListener(game.Menu);
            retry.onClick.AddListener(game.Begin);
            home.onClick.AddListener(game.Menu);
            for (int i = 0; i < options.Length; i++)
            {
                PlantType kind = game.level.plants[i];
                options[i].onClick.AddListener(() => game.Toggle(kind));
            }
        }

        public void Options()
        {
            if(day) { day.Options(); return; }
            for (int i = 0; i < numbers.Length; i++)
            {
                int slot = game.hand.IndexOf(game.level.plants[i]);
                numbers[i].text = slot < 0 ? "+" : (slot + 1).ToString();
                options[i].image.color = slot < 0 ? Ink : Mint;
            }
            deploy.interactable = game.hand.Count > 0;
        }

        public void RenderState(ScreenState state)
        {
            if(day) { day.RenderState(state); return; }
            title.SetActive(state == ScreenState.Title);
            choices.SetActive(state == ScreenState.Loadout);
            play.SetActive(state == ScreenState.Playing);
            pause.SetActive(state == ScreenState.Pause);
            result.SetActive(state == ScreenState.End);
            if (state == ScreenState.Loadout) Options();
            if (state == ScreenState.Playing)
            {
                for (int i = 0; i < cards.Length; i++)
                {
                    bool show = i < game.hand.Count;
                    cards[i].SetActive(show);
                    if (!show) continue;
                    cardLabels[i].text = game.hand[i].title;
                    prices[i].text = game.hand[i].price.ToString();
                }
            }
            if (state != ScreenState.End) return;
            var battle = game.Round;
            bool won = battle.Outcome == Result.Victory;
            heading.text = won ? "Победа!" : "Прорыв!";
            heading.color = won ? Mint : Coral;
            outcome.text = won ? "Дом в безопасности" : $"Линия {battle.LostLane + 1} потеряна";
            stats.text = $"Волна  {battle.WaveIndex + 1} / {game.level.waves.Length}      Отбито  {battle.Kills}";
        }

        public void Refresh(string reason, int aimLane, bool canDig)
        {
            if(day) { day.Refresh(reason,canDig); return; }
            var b = game.Round;
            energy.SetText("{0}", b.Energy);
            wave.SetText("ВОЛНА   {0} / {1}", b.WaveIndex + 1, game.level.waves.Length);
            if (b.TimeInWave < 0)
                countdown.SetText("Через {0} с   •   линия {1}", Mathf.Ceil(-b.TimeInWave), b.NextLane + 1);
            else countdown.text = "Отбейте атаку";
            for (int i = 0; i < game.hand.Count; ++i)
            {
                borders[i].color = i == game.Selected ? Mint : Ink;
                prices[i].color = b.Energy >= game.hand[i].price ? Gold : Coral;
            }
            if (reason == null) hint.SetText("E  Посадить  •  Линия {0}", aimLane + 1);
            else hint.text = reason;
            hint.color = reason == null ? Mint : Color.white;
            int urgent = -1;
            float closest = game.level.Z(2);
            for (int i = 0; i < lines.Length; ++i)
            {
                bool attacked = false;
                foreach (var e in b.enemies)
                {
                    if (e.lane != i || e.z > game.level.visibleFrom) continue;
                    attacked = true;
                    if (e.z < closest) { closest = e.z; urgent = i; }
                }
                lines[i].color = b.spent[i] ? Coral : attacked ? Gold : Mint;
            }
            if (urgent >= 0)
                warning.SetText("У дома!   Линия {0}", urgent + 1);
            else warning.text = "КОСИЛКИ";
            warning.color = urgent >= 0 ? Coral : Color.white;
        }
    }
}
