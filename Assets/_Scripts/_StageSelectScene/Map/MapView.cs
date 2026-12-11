using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapView : MonoBehaviour
{
    [SerializeField] private Room _roomPrefab;
    [SerializeField] private RectTransform _linePrefab;
    [SerializeField] private MapManager _mapManager;
    [SerializeField] private Image _circle;

    private const float RoomSpacing = 200f;
    private const float RoomHorizontalOffset = 28f;
    private const int RoomLayoutSeed = 317;
    private const float CurrentRoomHeightFraction = 0.2f;

    private static readonly Color RouteColor = new Color32(77, 72, 94, 180);
    private static readonly Color AvailableRouteColor = new Color32(173, 105, 39, 255);

    private readonly List<(Room From, Image Route)> _routes = new();
    private Room[][] _roomViews;
    private ScrollRect _scrollRect;
    private float _firstFloorY = -500f;

    public void Start()
    {
        _circle.raycastTarget = false;
        CreateMap(GameManager.Instance.GenerateMapData);
        _circle.sprite = GameManager.Instance.PlayerDataBase.GetPlayerData(GameManager.Instance.PlayerType).StageSerectIconImage;
    }

    /// <summary>
    /// マップツリーの表示
    /// </summary>
    /// <param name="mapData"></param>
    public void CreateMap(GenerateMapData mapData)
    {
        int floorCount = mapData.Floors.Length;
        _scrollRect = GetComponentInParent<ScrollRect>();
        if (_scrollRect != null && _scrollRect.content == transform && _scrollRect.viewport != null)
        {
            Canvas.ForceUpdateCanvases();
            float viewportHeight = _scrollRect.viewport.rect.height;
            float floorSpan = (floorCount - 1) * RoomSpacing;
            float contentHeight = viewportHeight + floorSpan;
            _scrollRect.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);
            _firstFloorY = viewportHeight * CurrentRoomHeightFraction - contentHeight * 0.5f;
        }
        else
        {
            _scrollRect = null;
        }

        _routes.Clear();
        _roomViews = new Room[floorCount][];
        System.Random layoutRandom = new(RoomLayoutSeed);

        for (int f = 0; f < floorCount; f++)
        {
            GenerateFloorData floorData = mapData.Floors[f];
            int roomCount = floorData.Rooms.Length;
            _roomViews[f] = new Room[roomCount];
            for (int r = 0; r < roomCount; r++)
            {
                Room room = Instantiate(_roomPrefab, transform);
                room.SetRoomData(floorData.Rooms[r], _mapManager);

                RectTransform rt = room.GetComponent<RectTransform>();

                rt.anchoredPosition = GetRoomPosition(f, r, roomCount, layoutRandom);

                _roomViews[f][r] = room;
            }
        }

        for (int f = 0; f < floorCount - 1; f++)
        {
            for (int r = 0; r < _roomViews[f].Length; r++)
            {
                GenerateRoomData roomData = mapData.Floors[f].Rooms[r];
                List<Room> nextRooms = new();

                foreach (int nextIndex in roomData.NextRoomIndices)
                {
                    nextRooms.Add(_roomViews[f + 1][nextIndex]);
                }

                _roomViews[f][r].SetNextRoom(nextRooms.ToArray());
            }
        }

        for (int f = 0; f < floorCount - 1; f++)
        {
            for (int r = 0; r < _roomViews[f].Length; r++)
            {
                GenerateRoomData data = mapData.Floors[f].Rooms[r];

                foreach (int next in data.NextRoomIndices)
                {
                    Room from = _roomViews[f][r];
                    Image route = DrawUILine(from.GetComponent<RectTransform>(), _roomViews[f + 1][next].GetComponent<RectTransform>());
                    _routes.Add((from, route));
                }
            }
        }

        UpdataPlayerPosition();
    }

    /// <summary>
    /// 部屋と部屋を線でつなぐ
    /// </summary>
    /// <param name="from"></param>
    /// <param name="to"></param>
    private Image DrawUILine(RectTransform from, RectTransform to)
    {
        RectTransform line = Instantiate(_linePrefab, transform);
        line.SetSiblingIndex(0);

        Vector2 start = from.anchoredPosition;
        Vector2 end = to.anchoredPosition;

        Vector2 dir = end - start;
        float distance = dir.magnitude;

        line.anchoredPosition = start + dir * 0.5f;

        line.sizeDelta = new Vector2(
            line.sizeDelta.x,
            distance
        );

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        line.localRotation = Quaternion.Euler(0, 0, angle - 90f);

        Image image = line.GetComponent<Image>();
        image.sprite = null;
        line.gameObject.AddComponent<MapRouteDashes>();
        return image;
    }

    /// <summary>
    /// 部屋の位置を決める
    /// </summary>
    /// <param name="floorIndex"></param>
    /// <param name="roomIndex"></param>
    /// <param name="roomCount"></param>
    /// <returns></returns>
    private Vector2 GetRoomPosition(int floorIndex, int roomIndex, int roomCount, System.Random layoutRandom)
    {
        float x = (roomIndex - (roomCount - 1) * 0.5f) * RoomSpacing;
        float y = _firstFloorY + floorIndex * RoomSpacing;
        x += Mathf.Lerp(-RoomHorizontalOffset, RoomHorizontalOffset, (float)layoutRandom.NextDouble());
        return new Vector2(x, y);
    }

    public void UpdataPlayerPosition()
    {
        GenerateMapData mapData = GameManager.Instance.GenerateMapData;
        int currentFloor = mapData.CurrentFloorIndex;
        _circle.transform.localPosition = _roomViews[currentFloor][mapData.CurrentRoomIndex].transform.localPosition;
        _circle.transform.SetAsLastSibling();

        if (_scrollRect != null)
        {
            _scrollRect.StopMovement();
            _scrollRect.verticalNormalizedPosition = (float)currentFloor / Mathf.Max(1, _roomViews.Length - 1);
        }

        RefreshSelectableRooms();
    }

    private void RefreshSelectableRooms()
    {
        int currentFloor = GameManager.Instance.GenerateMapData.CurrentFloorIndex;
        int currentIndex = GameManager.Instance.GenerateMapData.CurrentRoomIndex;

        Room currentRoom = _roomViews[currentFloor][currentIndex];
        Room[] nextRooms = currentRoom.NextRooms;
        foreach (var (from, route) in _routes)
            route.color = from == currentRoom ? AvailableRouteColor : RouteColor;

        foreach (var floor in _roomViews)
        {
            foreach (var room in floor)
            {
                bool selectable = nextRooms != null && System.Array.IndexOf(nextRooms, room) >= 0;
                room.SetSelectable(selectable);
            }
        }
    }
}