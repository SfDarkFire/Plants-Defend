using UnityEngine;
using TMPro;
using Image=UnityEngine.UI.Image;
using Button=UnityEngine.UI.Button;

namespace Daybreak
{
    // All persistent references are assigned in FrontYardDay. The prototype keeps its own HUD.
    public sealed class DayHud : MonoBehaviour
    {
        public Button[] levels;
        public TMP_Text[] levelNumbers, levelState, rosterText, costs, risks;
        public Image[] levelMarks, portraits, faces, enemies, flags;
        public TMP_Text cleared, loadTitle, loadInfo, help, caption, reward, imminent, pausedAt;
        public Image track, runner, prize, bearing;
        public Button next, plan, helpButton, closeHelp, hilltop;
        public Button dayTab, nightTab, poolTab, mistTab, roofTab, moonTab, clear;
        public Sprite flywheel, stove;
        public Image bossIcon;
        public Image bloom, shooter, bossHealth;
        public TMP_Text bossName;
        public GameObject bossPanel;
        public TMP_Text collection, conditions;
        public GameObject controls, label, tip, alert;
        public RectTransform rack;
        public Sprite lockIcon, checkIcon;
        public Color baseColor, mint, amber, coral, ink, muted;
        YardGame game;
        YardHud ui;

        public void Bind(YardGame owner,YardHud hud)
        {
            game=owner;
            ui=hud;
            for(int i=0;i<levels.Length;i++)
            {
                int index=i;
                levels[i].onClick.AddListener(()=>game.PickLevel(index));
            }
            for(int i=0;i<ui.options.Length;i++)
            {
                int index=i;
                ui.options[i].onClick.AddListener(()=>game.Toggle(game.Roster[index]));
            }
            dayTab.onClick.AddListener(()=>Map(0));
            nightTab.onClick.AddListener(()=>Map(1));
            poolTab.onClick.AddListener(()=>Map(2));
            mistTab.onClick.AddListener(()=>Map(3));
            roofTab.onClick.AddListener(()=>Map(4));
            if(moonTab)moonTab.onClick.AddListener(()=>Map(5));
            clear.onClick.AddListener(()=>{ game.hand.Clear(); Options(); });
            ui.deploy.onClick.AddListener(game.Begin);
            ui.back.onClick.AddListener(game.Menu);
            ui.resume.onClick.AddListener(game.Resume);
            ui.leave.onClick.AddListener(game.Menu);
            ui.retry.onClick.AddListener(game.Begin);
            ui.home.onClick.AddListener(game.Menu);
            plan.onClick.AddListener(()=>game.PickLevel(game.LevelIndex));
            next.onClick.AddListener(()=>game.PickLevel(game.LevelIndex+1));
            if (hilltop) hilltop.onClick.AddListener(game.ReturnToHilltop);
            helpButton.onClick.AddListener(()=>ShowHelp(true));
            closeHelp.onClick.AddListener(()=>ShowHelp(false));
        }

        public void ShowHelp(bool open)
        {
            ui.title.SetActive(!open);
            controls.SetActive(open);
        }

        void Map(int page)
        {
            bool roof=page==4;
            if(moonTab)
            {
                moonTab.image.color=page==5?new Color32(160,188,255,255):baseColor;
                moonTab.GetComponentInChildren<TMP_Text>().color=page==5?ink:Color.white;
            }
            roofTab.image.color=roof?amber:baseColor;
            roofTab.GetComponentInChildren<TMP_Text>().color=roof?ink:Color.white;
            bool night=page==1;
            bool fog=page==3;
            bool pool=page==2;
            game.Preview(game.campaign.levels[page*10]);
            bloom.sprite=game.Roster[page==5?27:roof?22:fog?19:pool?13:night?7:0].portrait;
            shooter.sprite=game.Roster[page==5?29:roof?23:fog?17:pool?12:night?8:1].portrait;
            mistTab.image.color=fog ? new Color32(203,176,255,255) : baseColor;
            mistTab.GetComponentInChildren<TMP_Text>().color=fog?ink:Color.white;
            dayTab.image.color=page==0 ? mint : baseColor;
            poolTab.image.color=pool?new Color32(72,231,211,255):baseColor;
            poolTab.GetComponentInChildren<TMP_Text>().color=pool?ink:Color.white;
            nightTab.image.color=night ? new Color32(138,216,255,255) : baseColor;
            dayTab.GetComponentInChildren<TMP_Text>().color=page==0?ink:Color.white;
            nightTab.GetComponentInChildren<TMP_Text>().color=night?ink:Color.white;
            int won=0;
            for(int i=0;i<levels.Length;i++)
            {
                levels[i].gameObject.SetActive(i/10==page);
                bool active=game.Progress.Available(i);
                bool complete=game.Progress.Cleared(i);
                if(complete && i/10==page) won++;
                levels[i].interactable=active;
                levels[i].image.color=complete?mint:active?amber:baseColor;
                levelNumbers[i].color=active?ink:muted;
                levelState[i].color=active?ink:muted;
                levelState[i].text=complete?"Пройден":active?"Играть":"Закрыт";
                levelMarks[i].enabled=complete||!active;
                levelMarks[i].sprite=complete?checkIcon:lockIcon;
                levelMarks[i].color=complete?ink:muted;
            }
            cleared.text=!game.Progress.Available(page*10) ? $"После уровня {page*10}" : $"Пройдено  {won} / 10";
        }

        public void Options()
        {
            var l=game.level;
            collection.text=$"ВАШИ РАСТЕНИЯ    {game.hand.Count} / 8";
            conditions.text=l.initialPot ? "Ночная крыша   •   15 горшков   •   Нет солнца с неба" : l.roof ? "Крыша   •   5 линий по 10 клеток" : l.Foggy ? "Ночной бассейн   •   Туман с 4-й клетки" : l.backyard ? "Бассейн   •   Вода на линиях 3 и 4" : l.night ? "Ночь   •   Энергию дают только растения" : "День   •   Энергия падает с неба";
            conditions.color=l.night ? new Color32(138,216,255,255) : amber;
            clear.interactable=game.hand.Count>0;
            loadTitle.text=$"{game.LevelIndex+1:00}   {l.title}";
            loadInfo.text=l.finale?$"Энергия {l.startEnergy}   •   Финальный бой":$"Энергия {l.startEnergy}  •  Флагов {l.schedule.flags.Length}  •  Врагов {l.schedule.Timeline().Length}";
            for(int i=0;i<ui.options.Length;i++)
            {
                var plant=game.Roster[i];
                bool available=game.Progress.Has(plant);
                int number=game.hand.IndexOf(plant);
                ui.options[i].interactable=available && (number>=0 || game.hand.Count<8);
                ui.options[i].image.color=number<0 ? baseColor : mint;
                ui.numbers[i].color=number<0?muted:ink;
                ui.numbers[i].text=number>=0?(number+1).ToString():available?"+":"";
                portraits[i].sprite=available?plant.portrait:lockIcon;
                portraits[i].color=available?Color.white:muted;
                costs[i].text=available?plant.price.ToString():"";
                var unlock=System.Array.FindIndex(game.campaign.levels,v=>v.reward==plant)+1;
                rosterText[i].text=available?$"<b>{plant.title}</b>\n<color=#B2D7CE>{plant.description}</color>":
                    $"<color=#97BDB8>После уровня {unlock}</color>";
            }
            int slot=0;
            if(l.finale)
            {
                enemies[slot].sprite=flywheel;
                risks[slot++].text="<b>Маховик</b>\nБейте по свободным линиям";
            }
            foreach(var kind in game.campaign.enemies)
            {
                if(l.finale?System.Array.IndexOf(l.finale.crew,kind)<0:!System.Array.Exists(l.schedule.arrivals,a=>a.type==kind)) continue;
                enemies[slot].sprite=kind.portrait;
                risks[slot++].text=$"<b>{kind.title}</b>\n<color=#BCDAD6>{kind.description}</color>";
            }
            for(int i=0;i<enemies.Length;i++) enemies[i].transform.parent.gameObject.SetActive(i<slot);
            ui.deploy.interactable=game.ValidHand();
            bool starved=l.night && !game.hand.Exists(p=>p.IsGenerator);
            bool exposed=l.backyard && !game.hand.Exists(p=>p.Aquatic && (p.damage>0 || p.ability==Botany.Float));
            bool dryExposed=l.backyard && !game.hand.Exists(p=>!p.Aquatic && p.damage>0);
            bool noPot=l.roof && !l.initialPot && !game.hand.Exists(p=>p.ability==Botany.Rootpot);
            bool flat=l.roof && !game.hand.Exists(p=>p.Lobbed);
            help.color=!ui.deploy.interactable ? coral : starved || exposed || dryExposed || noPot || flat ? amber : muted;
            help.text=!ui.deploy.interactable ? "Нужен атакующий вид по стартовой цене." :
                l.initialPot && starved ? "Ночью нет солнца с неба. Возьмите Златоцвет или Лунник." :
                l.finale ? "Машина давит 2 × 3 клетки. Ставьте Зонтичник рядом с важными растениями." :
                l.initialPot ? "Три ряда Корневиков уже стоят у дома. На скате полезны катапульты." :
                noPot ? "Без Корневика на скате растёт только Молодило. На площадке горшок не нужен." :
                flat ? "Перегиб закрывает прямые выстрелы. Возьмите Лещину или другую катапульту." :
                l.roof ? "На скате начните с Корневика. Катапульты стреляют через перегиб крыши." :
                starved ? (game.Progress.Has(game.Roster[7]) ? "Без Златоцвета или Лунника запас энергии не пополнится." :
                    "Без Златоцвета запас энергии не пополнится.") :
                dryExposed ? "Для защиты газона выберите стрелка, который растёт на суше." :
                exposed ? "Для защиты воды выберите Плавунок или водное растение." :
                l.Foggy ? "Физалис освещает 3 линии. Ночью энергию дают только растения." :
                l.backyard ? "На воде обычным растениям нужен Плавунок. По бассейну можно ходить." :
                game.hand.Count==8 ? "Набор полон. Нажмите на выбранное растение, чтобы заменить его." :
                "Порядок выбора задаёт клавиши 1–8. Повторный клик убирает вид.";
        }

        void PrepareHud()
        {
            bossPanel.SetActive(false);
            int n=game.hand.Count;
            for(int i=0;i<ui.cards.Length;i++)
            {
                ui.cards[i].SetActive(i<n);
                if(i>=n) continue;
                var kind=game.hand[i];
                faces[i].sprite=kind.portrait;
                ui.prices[i].text=kind.price.ToString();
                ((RectTransform)ui.cards[i].transform).anchoredPosition=new Vector2((i-(n-1)*.5f)*91,0);
            }
            var b=game.Round;
            for(int i=0;i<ui.lines.Length;i++)
            {
                ui.lines[i].gameObject.SetActive(i<game.level.lanes);
                ui.lines[i].rectTransform.anchoredPosition=new Vector2((i-(game.level.lanes-1)*.5f)*20,0);
            }
            var times=game.level.schedule.flags;
            for(int i=0;i<flags.Length;i++)
            {
                flags[i].gameObject.SetActive(i<times.Length);
                if(i<times.Length)
                    flags[i].rectTransform.anchoredPosition=new Vector2(446*(times[i]/Mathf.Max(.1f,b.EndAt)),14);
            }
        }

        public void RenderState(ScreenState state)
        {
            controls.SetActive(false);
            ui.title.SetActive(state==ScreenState.Title);
            ui.choices.SetActive(state==ScreenState.Loadout);
            ui.pause.SetActive(state==ScreenState.Pause);
            ui.play.SetActive(state==ScreenState.Playing);
            ui.result.SetActive(state==ScreenState.End);
            if(state==ScreenState.Title) Map(game.LevelIndex/10);
            if(state==ScreenState.Loadout) Options();
            if(state==ScreenState.Playing) PrepareHud();
            if(state==ScreenState.Pause) pausedAt.text=$"Уровень {game.LevelIndex+1}     •     {game.level.title}";
            if(state!=ScreenState.End) return;
            var b=game.Round;
            bool won=b.Outcome==Result.Victory;
            bool last=game.LevelIndex==game.campaign.levels.Length-1;
            ui.heading.text=won?(last?"Крыша защищена!":"Победа!"):"Прорыв!";
            ui.heading.color=won?mint:coral;
            ui.outcome.text=won?$"Уровень {game.LevelIndex+1} пройден":$"Потеряна линия {b.LostLane+1}";
            ui.stats.text=game.level.finale?$"Маховик  {b.BossHP} ОЗ     •     Отбито  {b.Kills} / {b.Total}":$"Отбито  {b.Kills} / {b.Total}      •      Флаги  {b.FlagsPassed} / {game.level.schedule.flags.Length}";
            prize.enabled=game.Earned!=null;
            if(game.Earned) prize.sprite=game.Earned.portrait;
            reward.text=game.Earned?$"Новое растение\n<b>{game.Earned.title}</b>":
                !won?"Измените набор и попробуйте снова":last?"Все уровни пройдены":"Дом в безопасности";
            next.gameObject.SetActive(won&&!last);
            plan.gameObject.SetActive(!won||last);
        }

        public void Refresh(string reason,bool canDig)
        {
            var b=game.Round;
            ui.energy.SetText("{0}",b.Energy);
            track.rectTransform.sizeDelta=new Vector2(446*b.Progress,8);
            runner.rectTransform.anchoredPosition=new Vector2(446*b.Progress,0);
            for(int i=0;i<game.level.schedule.flags.Length;i++)
                flags[i].color=i<b.FlagsPassed?mint:amber;
            for(int i=0;i<game.hand.Count;i++)
            {
                bool afford=b.Energy>=game.hand[i].price;
                ui.borders[i].color=i==game.Selected?mint:baseColor;
                ui.prices[i].color=afford?amber:coral;
                faces[i].color=afford?Color.white:new Color(.65f,.7f,.73f);
            }
            label.SetActive(game.NameTime>0);
            if(game.NameTime>0) caption.text=game.hand[game.Selected].title;
            ui.hint.text=canDig?"F   Выкопать":reason==null?"E   Посадить":"×   "+reason;
            ui.hint.color=canDig?amber:reason==null?Color.white:coral;
            Walker boss=null;
            if(game.level.roof)
                foreach(var e in b.enemies)
                    if(e.type.trait==Trait.Stovemaker && !e.crossing){boss=e;break;}
            bossPanel.SetActive(boss!=null || game.level.finale);
            if(bossIcon)bossIcon.sprite=game.level.finale?flywheel:stove;
            if(game.level.finale)
            {
                bossName.text=b.BossHP>0?$"Маховик   {b.BossHP}":"Маховик повержен";
                bossName.color=amber;
                bossHealth.rectTransform.sizeDelta=new Vector2(151*(1-b.Progress),6);
                bossHealth.color=coral;
            }
            else if(boss!=null)
            {
                bossName.text=boss.Open?"Печник • Урон ×2":"Печник";
                bossName.color=boss.Open?amber:Color.white;
                bossHealth.rectTransform.sizeDelta=new Vector2(151f*boss.hp/boss.type.health,6);
                bossHealth.color=boss.Open?amber:coral;
            }
            int danger=-1;
            float closest=game.level.Z(2);
            for(int i=0;i<game.level.lanes;i++)
            {
                bool threat=false;
                foreach(var e in b.enemies)
                {
                    if(e.lane!=i || e.z>game.level.visibleFrom || b.Visibility(e)<=0) continue;
                    threat=true;
                    if(e.z<closest) { closest=e.z; danger=i; }
                }
                ui.lines[i].color=b.spent[i]?coral:threat?amber:mint;
            }
            if(b.Warning is >=0 and <=3)
            {
                alert.SetActive(true);
                bearing.gameObject.SetActive(false);
                imminent.text=$"Машина!   {Mathf.CeilToInt(b.Warning)} с";
                imminent.color=coral;
                return;
            }
            float remaining=b.NextAt-b.TimeInWave;
            bool warning=remaining<=4 && b.NextLane>=0 &&
                (!game.level.Foggy || (b.FlagsPassed<game.level.schedule.flags.Length &&
                 Mathf.Abs(game.level.schedule.flags[b.FlagsPassed]-b.NextAt)<.01f));
            alert.SetActive(danger>=0 || warning);
            bearing.gameObject.SetActive(danger>=0);
            if(danger>=0)
            {
                var camera=game.eye.transform;
                var delta=new Vector3(game.level.X(danger),camera.position.y,closest)-camera.position;
                float angle=Vector3.SignedAngle(Vector3.ProjectOnPlane(camera.forward,Vector3.up),delta,Vector3.up);
                bearing.rectTransform.localRotation=Quaternion.Euler(0,0,-angle);
                imminent.SetText("У дома!   Линия {0}",danger+1);
            }
            else if(warning)
            {
                var f=game.level.schedule.flags;
                if(b.FlagsPassed<f.Length && Mathf.Abs(f[b.FlagsPassed]-b.NextAt)<.01f)
                    imminent.SetText("Волна через {0} с",Mathf.Ceil(remaining));
                else imminent.SetText("Линия {0}   •   {1} с",b.NextLane+1,Mathf.Ceil(remaining));
            }
            imminent.color=danger>=0?coral:amber;
        }
    }
}
