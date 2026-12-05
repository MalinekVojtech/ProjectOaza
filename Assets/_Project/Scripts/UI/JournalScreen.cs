using System;
using System.Collections.Generic;
using ProjectOaza.AI;
using ProjectOaza.Combat;
using ProjectOaza.Core;
using ProjectOaza.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>
    /// Jack's journal: enemies, weapons, people and notes, each on its own tab.
    /// Everything stays hidden until the player has found it.
    /// </summary>
    public sealed class JournalScreen : MonoBehaviour
    {
        private const string SelectedTabColor = "#9BE564";
        private const string Hidden = "???";

        [Header("Content")]
        [SerializeField] private EnemyData[] entries;
        [SerializeField] private WeaponData[] weapons;
        [SerializeField] private GrenadeData[] throwables;
        [SerializeField] private SpeakerData[] people;
        [SerializeField] private NoteData[] notes;

        [Header("List")]
        [SerializeField] private Transform list;
        [SerializeField] private ListButton entryPrefab;
        [SerializeField] private ListButton backButton;
        [SerializeField] private TMP_Text progressText;

        [Header("Tabs: enemies, weapons, people, notes")]
        [SerializeField] private ListButton[] tabs;

        [Header("Page")]
        [SerializeField] private GameObject page;
        [SerializeField] private TMP_Text emptyPage;
        [SerializeField] private Image portrait;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text statsText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text tipText;

        [Header("Sound")]
        [Tooltip("Turning to another tab or entry.")]
        [SerializeField] private SoundData pageSound;

        [Header("Note page")]
        [SerializeField] private GameObject notePage;
        [SerializeField] private TMP_Text noteTitleText;
        [SerializeField] private TMP_Text noteAuthorText;
        [SerializeField] private TMP_Text noteBodyText;

        private static readonly string[] TabNames = { "Enemies", "Weapons", "People", "Notes" };
        private static readonly string[] ProgressWords = { "Discovered", "Found", "Met", "Found" };

        private static readonly string[] EmptyTexts =
        {
            "Jack's notebook is still empty.\nEvery infected you meet gets a page here.",
            "No weapons yet.\nEvery weapon you pick up gets a page here.",
            "You have not met anyone yet.\nEveryone you talk to gets a page here.",
            "No notes found yet.\nLook for glowing papers around the island."
        };

        private readonly List<ListButton> buttons = new List<ListButton>();
        private readonly List<Entry> shown = new List<Entry>();
        private int tab;

        public event Action Closed;

        private void Awake()
        {
            int most = Mathf.Max(Mathf.Max(entries.Length, weapons.Length + throwables.Length),
                Mathf.Max(people.Length, notes.Length));
            for (int i = 0; i < most; i++)
            {
                ListButton button = Instantiate(entryPrefab, list);
                int index = i;
                button.Clicked += () =>
                {
                    GameAudio.PlayUi(pageSound);
                    ShowPage(shown[index]);
                };
                buttons.Add(button);
            }

            backButton.Show("Back", "", true);
            backButton.Clicked += Close;
            for (int i = 0; i < tabs.Length; i++)
            {
                int tabIndex = i;
                tabs[i].Clicked += () => SelectTab(tabIndex);
            }
        }

        private void OnEnable()
        {
            Refresh();
        }

        public void Open()
        {
            gameObject.SetActive(true);
        }

        public void Close()
        {
            gameObject.SetActive(false);
            Closed?.Invoke();
        }

        private void SelectTab(int index)
        {
            GameAudio.PlayUi(pageSound);
            tab = index;
            Refresh();
        }

        private void Refresh()
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                string label = TabNames[i];
                tabs[i].Show(i == tab ? $"<color={SelectedTabColor}>{label}</color>" : label, "", true);
            }

            shown.Clear();
            switch (tab)
            {
                case 1:
                    AddWeapons();
                    break;
                case 2:
                    AddPeople();
                    break;
                case 3:
                    AddNotes();
                    break;
                default:
                    AddEnemies();
                    break;
            }

            int found = 0;
            Entry first = null;
            for (int i = 0; i < buttons.Count; i++)
            {
                bool isUsed = i < shown.Count;
                buttons[i].gameObject.SetActive(isUsed);
                if (!isUsed)
                {
                    continue;
                }

                Entry entry = shown[i];
                if (entry.IsUnlocked)
                {
                    found++;
                    first ??= entry;
                }

                buttons[i].Show(entry.IsUnlocked ? entry.Title : Hidden, entry.ListDetail, entry.IsUnlocked);
            }

            progressText.text = $"{ProgressWords[tab]} {found} / {shown.Count}";
            ShowPage(first);
        }

        private void AddEnemies()
        {
            foreach (EnemyData enemy in entries)
            {
                bool isSeen = Bestiary.IsSeen(enemy.name);
                int kills = Bestiary.GetKills(enemy.name);
                // Bosses hurt mostly with their special attacks, so their basic damage would mislead.
                string damage = enemy.IsBoss ? string.Empty : $"Damage {enemy.AttackDamage:0}    ";
                shown.Add(new Entry
                {
                    IsUnlocked = isSeen,
                    Title = enemy.DisplayName,
                    ListDetail = isSeen ? $"{kills} killed" : "Not met yet",
                    Image = enemy.Portrait,
                    Heading = enemy.IsBoss
                        ? $"{enemy.DisplayName}  <size=60%><color=#D9452C>BOSS</color></size>"
                        : enemy.DisplayName,
                    Stats = $"Health {enemy.MaxHealth:0}    Speed {enemy.MoveSpeed:0.#}    {damage}Killed {kills}",
                    Body = enemy.Description,
                    Tip = enemy.Tip
                });
            }
        }

        private void AddWeapons()
        {
            foreach (WeaponData weapon in weapons)
            {
                bool isGun = weapon is RangedWeaponData;
                string stats = weapon is RangedWeaponData gun
                    ? $"Damage {gun.Damage:0}{(gun.PelletCount > 1 ? $" x{gun.PelletCount}" : "")}    " +
                      $"Magazine {gun.MagazineSize}    Reload {gun.ReloadTime:0.0} s"
                    : $"Damage {weapon.Damage:0}    Reach {weapon.Range:0.#} m    {1f / weapon.AttackInterval:0.#} hits/s";
                shown.Add(new Entry
                {
                    IsUnlocked = Codex.IsUnlocked(Codex.Weapons, weapon.name),
                    Title = weapon.DisplayName,
                    ListDetail = isGun ? $"Gun, key {weapon.Slot}" : "Melee, key 1",
                    Image = weapon.Icon,
                    Heading = weapon.DisplayName,
                    Stats = stats,
                    Body = weapon.Description,
                    Tip = isGun ? "Gunshots are loud and bring zombies running." : "Quiet, and never runs out of ammo."
                });
            }

            foreach (GrenadeData throwable in throwables)
            {
                shown.Add(new Entry
                {
                    IsUnlocked = Codex.IsUnlocked(Codex.Weapons, throwable.name),
                    Title = throwable.DisplayName,
                    ListDetail = "Throwable",
                    Image = throwable.Icon,
                    Heading = throwable.DisplayName,
                    Stats = $"Damage {throwable.Damage:0}    Radius {throwable.Radius:0.#} m    " +
                            $"Carry {throwable.MaxCount + throwable.MaxBonus}",
                    Body = throwable.Description,
                    Tip = string.Empty
                });
            }
        }

        private void AddPeople()
        {
            foreach (SpeakerData person in people)
            {
                bool isMet = Codex.IsUnlocked(Codex.People, person.name);
                shown.Add(new Entry
                {
                    IsUnlocked = isMet,
                    Title = person.DisplayName,
                    ListDetail = isMet ? person.Role : "Not met yet",
                    Image = person.Portrait,
                    Heading = $"<color=#{ColorUtility.ToHtmlStringRGB(person.Color)}>{person.DisplayName}</color>",
                    Stats = person.Role,
                    Body = person.Bio,
                    Tip = string.Empty
                });
            }
        }

        private void AddNotes()
        {
            foreach (NoteData note in notes)
            {
                bool isRead = NoteArchive.IsRead(note.name);
                shown.Add(new Entry
                {
                    IsUnlocked = isRead,
                    IsNote = true,
                    Title = note.Title,
                    ListDetail = isRead ? string.Empty : "Not found yet",
                    Heading = note.Title,
                    Stats = note.Author,
                    Body = note.Text
                });
            }
        }

        private void ShowPage(Entry entry)
        {
            bool hasEntry = entry != null;
            page.SetActive(hasEntry && !entry.IsNote);
            notePage.SetActive(hasEntry && entry.IsNote);
            emptyPage.gameObject.SetActive(!hasEntry);
            emptyPage.text = EmptyTexts[tab];
            if (!hasEntry)
            {
                return;
            }

            if (entry.IsNote)
            {
                noteTitleText.text = entry.Heading;
                noteAuthorText.text = entry.Stats;
                noteBodyText.text = entry.Body;
                return;
            }

            portrait.sprite = entry.Image;
            portrait.enabled = entry.Image != null;
            nameText.text = entry.Heading;
            statsText.text = entry.Stats;
            descriptionText.text = entry.Body;
            tipText.text = string.IsNullOrEmpty(entry.Tip) ? string.Empty : $"<color=#9BE564>Tip:</color> {entry.Tip}";
        }

        /// <summary>One line in the list and the page it opens.</summary>
        private sealed class Entry
        {
            public bool IsUnlocked;
            public bool IsNote;
            public string Title;
            public string ListDetail;
            public Sprite Image;
            public string Heading;
            public string Stats;
            public string Body;
            public string Tip;
        }
    }
}
