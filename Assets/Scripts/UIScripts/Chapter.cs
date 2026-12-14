using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Chapter : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioClip openBookClip, closeBookClip;
    [SerializeField] private Button bookButton;
    [SerializeField] private Button leftButton, rightButoon;
    [SerializeField] private Bookmarks bookmarks;
    [SerializeField] private Bookmarks filterBookmarks, filterBookmarksItem;
    [SerializeField] private int numberPages, currentPage;

    private int numberIcons;
    private string filter;
    private GameObject[] icons, filterIcons;

    [SerializeField] private UnlockSystem unlockSystem;
    [SerializeField] private Pause pause;

    Button backdrop;
    bool closing;
    bool requireSkillPoint;
    bool ignoreHeldPointer;
    readonly List<RaycastResult> pointerHits = new List<RaycastResult>();

    public Button BookButton
    {
        get
        {
            return bookButton;
        }
    }

    public void AddChapter(GameObject ChapterObject, string Filter)
    {
        filter = Filter;
        currentPage = 1;

        int IconsLength = 0;

        if (filter == "")
        {
            string englishTitle = ChapterEnglishTitle(ChapterObject);
            if (englishTitle == "Items")
            {
                filterBookmarksItem.gameObject.SetActive(true);
                filterBookmarks.gameObject.SetActive(false);
            }
            else if (englishTitle == "Achievements" || englishTitle == "Settings" || englishTitle == "Credits")
            {
                filterBookmarksItem.gameObject.SetActive(false);
                filterBookmarks.gameObject.SetActive(false);
            }
            else
            {
                filterBookmarksItem.gameObject.SetActive(false);
                filterBookmarks.gameObject.SetActive(true);
            }

            if (numberIcons == 0)
            {
                for (int i = 0; i < ChapterObject.transform.childCount; i++)
                {
                    if (ChapterObject.transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition.y > -ChapterObject.GetComponent<RectTransform>().sizeDelta.y)
                    {
                        numberIcons += 1;
                    }
                }
            }


            for (int i = 0; i < ChapterObject.transform.childCount; i++)
            {
                IconsLength += 1;
            }

            icons = new GameObject[IconsLength];

            for (int i = 0; i < ChapterObject.transform.childCount; i++)
            {
                icons[i] = ChapterObject.transform.GetChild(i).gameObject;
            }

            for (int i = 0; i < IconsLength; i++)
            {
                if (i < numberIcons)
                {
                    icons[i].SetActive(true);
                    icons[i].GetComponent<Icon>().UpdateLoked();
                }
                else
                {
                    icons[i].SetActive(false);
                }
            }
        }
        else
        {
            for (int i = 0; i < icons.Length; i++)
            {
                if (icons[i].GetComponent<Icon>().engType == filter)
                {
                    icons[i].SetActive(true);
                    IconsLength += 1;
                }
                else
                {
                    icons[i].SetActive(false);
                }
            }

            filterIcons = new GameObject[IconsLength];

            for (int i = 0; i < icons.Length; i++)
            {
                if (icons[i].GetComponent<Icon>().engType == filter)
                {
                    for (int j = 0; j < filterIcons.Length; j++)
                    {
                        if(filterIcons[j] == null)
                        {
                            filterIcons[j] = icons[i];
                            break;
                        }
                    }
                }
            }

            for (int i = 0; i < IconsLength; i++)
            {
                if (i < numberIcons)
                {
                    filterIcons[i].SetActive(true);
                    filterIcons[i].GetComponent<Icon>().UpdateLoked();
                }
                else
                {
                    filterIcons[i].SetActive(false);
                }
            }
        }

        float Numbers = numberIcons;
        numberPages = Mathf.CeilToInt(IconsLength / Numbers);

        OpenFirstIcon();

        rightButoon.transform.parent.gameObject.SetActive(false);
        leftButton.transform.parent.gameObject.SetActive(false);

        if (numberIcons < IconsLength)
        {
            rightButoon.transform.parent.gameObject.SetActive(true);
        }
    }

    public void ScrollingRight()
    {
        leftButton.transform.parent.gameObject.SetActive(true);
        currentPage += 1;

        if(filter == "")
        {
            for (int i = 0; i < icons.Length; i++)
            {
                if (i < numberIcons * currentPage && i >= numberIcons * (currentPage - 1))
                {
                    icons[i].gameObject.SetActive(true);
                    icons[i].GetComponent<Icon>().UpdateLoked();
                }
                else
                {
                    icons[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            for (int i = 0; i < filterIcons.Length; i++)
            {
                if (i < numberIcons * currentPage && i >= numberIcons * (currentPage - 1))
                {
                    filterIcons[i].SetActive(true);
                    filterIcons[i].GetComponent<Icon>().UpdateLoked();
                }
                else
                {
                    filterIcons[i].SetActive(false);
                }
            }
        }


        OpenFirstIcon();

        if (currentPage == numberPages)
        {
            rightButoon.transform.parent.gameObject.SetActive(false);
        }
        else
        {
            rightButoon.transform.parent.gameObject.SetActive(true);
        }

        rightButoon.onClick.RemoveListener(ScrollingRight);
    }
    public void ScrollingLeft()
    {
        rightButoon.transform.parent.gameObject.SetActive(true);
        currentPage -= 1;

        if(filter == "")
        {
            for (int i = 0; i < icons.Length; i++)
            {
                if (i >= numberIcons * (currentPage - 1) && i < numberIcons * currentPage)
                {
                    icons[i].gameObject.SetActive(true);
                    icons[i].GetComponent<Icon>().UpdateLoked();
                }
                else
                {
                    icons[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            for (int i = 0; i < filterIcons.Length; i++)
            {
                if (i < numberIcons * currentPage && i >= numberIcons * (currentPage - 1))
                {
                    filterIcons[i].SetActive(true);
                    filterIcons[i].GetComponent<Icon>().UpdateLoked();
                }
                else
                {
                    filterIcons[i].SetActive(false);
                }
            }
        }

        OpenFirstIcon();

        if (currentPage == 1)
        {
            leftButton.transform.parent.gameObject.SetActive(false);
        }
        else
        {
            leftButton.transform.parent.gameObject.SetActive(true);
        }

        leftButton.onClick.RemoveListener(ScrollingLeft);
    }

    void OpenFirstIcon()
    {
        bookmarks.ChapterText.gameObject.SetActive(true);
        bookmarks.InteractableBookmarks(true);
        filterBookmarks.InteractableBookmarks(true);
        filterBookmarksItem.InteractableBookmarks(true);

        for (int i = 0; i < icons.Length; i++)
        {
            if (icons[i].gameObject.activeInHierarchy)
            {
                if (icons[i].GetComponent<EnemyIcon>())
                {
                    icons[i].GetComponent<EnemyIcon>().OpenInfo();
                }
                else if (icons[i].GetComponent<LocationIcon>())
                {
                    icons[i].GetComponent<LocationIcon>().OpenInfo();
                }
                else
                {
                    icons[i].GetComponent<Icon>().OpenInfo();
                }

                break;
            }
        }
    }

    public void ClearPages()
    {
        icons[0].GetComponent<Icon>().CloseInfo();

        bookmarks.ChapterText.gameObject.SetActive(false);

        for (int i = 0; i < icons.Length; i++)
        {
            icons[i].gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!isActiveAndEnabled || closing || EventSystem.current == null)
        {
            return;
        }

        if (ignoreHeldPointer)
        {
            if (!Input.GetMouseButton(0))
            {
                ignoreHeldPointer = false;
            }

            return;
        }

        if (!Input.GetMouseButtonDown(0) || OverBookControl())
        {
            return;
        }

        CloseFromOutside();
    }

    bool OverBookControl()
    {
        PointerEventData pointer = new PointerEventData(EventSystem.current);
        pointer.position = Input.mousePosition;
        pointerHits.Clear();
        EventSystem.current.RaycastAll(pointer, pointerHits);

        for (int i = 0; i < pointerHits.Count; i++)
        {
            Button button = pointerHits[i].gameObject.GetComponentInParent<Button>();
            if (button != null && button != backdrop && button.interactable)
            {
                return true;
            }
        }

        return false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        CloseFromOutside();
    }

    public void RequireSkillPoint()
    {
        requireSkillPoint = true;
        ignoreHeldPointer = Input.GetMouseButton(0);
    }

    public void SkillPointSpent()
    {
        requireSkillPoint = false;
        ignoreHeldPointer = false;
    }

    public void CloseFromOutside()
    {
        if (!gameObject.activeInHierarchy || closing || ignoreHeldPointer || requireSkillPoint || SkillPointPending())
        {
            return;
        }

        Open_Close_Book();
    }

    public void Open_Close_Book()
    {
        if (closing)
        {
            return;
        }

        bookButton.interactable = false;
        bookmarks.gameObject.SetActive(false);
        filterBookmarks.gameObject.SetActive(false);
        filterBookmarksItem.gameObject.SetActive(false);

        rightButoon.transform.parent.gameObject.SetActive(false);
        leftButton.transform.parent.gameObject.SetActive(false);

        if (gameObject.activeInHierarchy)
        {
            closing = true;
            FindObjectOfType<Tutorial>().CompleteTutorial(3);

            audioSource.clip = closeBookClip;
            audioSource.Play();

            ClearPages();
            GetComponent<Animator>().SetTrigger("Close");
        }
        else
        {
            pause.PauseGame(true);
            ShowBackdrop();

            gameObject.SetActive(true);

            audioSource.clip = openBookClip;
            audioSource.Play();
        }
    }

    bool SkillPointPending()
    {
        Icon icon = transform.GetChild(0).GetChild(0).GetChild(0).GetComponent<Icon>();
        return icon != null && icon.IconInfo.AddPointButton.gameObject.activeInHierarchy;
    }

    void ShowBackdrop()
    {
        if (backdrop == null)
        {
            GameObject blocker = new GameObject("BookBackdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            blocker.transform.SetParent(transform.parent, false);

            RectTransform rect = blocker.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image image = blocker.GetComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0f);
            image.raycastTarget = true;

            backdrop = blocker.GetComponent<Button>();
            backdrop.transition = Selectable.Transition.None;
            backdrop.onClick.AddListener(CloseFromOutside);
        }

        transform.parent.SetAsLastSibling();
        backdrop.transform.SetSiblingIndex(transform.GetSiblingIndex());
        transform.SetAsLastSibling();
        backdrop.gameObject.SetActive(true);
    }

    string openEnglishTitle;

    public void SetEnglishTitle(string title)
    {
        openEnglishTitle = title ?? "";
    }

    string ChapterEnglishTitle(GameObject chapterObject)
    {
        if (!string.IsNullOrEmpty(openEnglishTitle))
        {
            return openEnglishTitle;
        }

        if (bookmarks != null && bookmarks.BookmarksMass != null && chapterObject != null)
        {
            Bookmark[] marks = bookmarks.BookmarksMass;
            for (int i = 0; i < marks.Length; i++)
            {
                if (marks[i] != null && marks[i].chapterObject == chapterObject && !string.IsNullOrEmpty(marks[i].englishChapterText))
                {
                    return marks[i].englishChapterText;
                }
            }
        }

        return bookmarks != null && bookmarks.ChapterText != null ? bookmarks.ChapterText.text : "";
    }

    public void OpenBook()
    {
        bookmarks.gameObject.SetActive(true);
        filterBookmarks.gameObject.SetActive(true);
        bookmarks.SelectChapter(bookmarks.BookmarksMass[0]);

        unlockSystem.StopAllCoroutines();
        bookButton.transform.GetChild(0).GetComponent<Image>().color = new Color32(255,255,255,255);

        if (transform.GetChild(0).GetChild(0).GetChild(0).GetComponent<Icon>().IconInfo.AddPointButton.gameObject.activeInHierarchy)
        {
            bookButton.interactable = false;
        }
        else
        {
            bookButton.interactable = true;
        }
    }
    public void CloseBook()
    {
        closing = false;
        if (backdrop != null)
        {
            backdrop.gameObject.SetActive(false);
        }

        pause.PauseGame(false);

        bookButton.interactable = true;
        gameObject.SetActive(false);
    }
}