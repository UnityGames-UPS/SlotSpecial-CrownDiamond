using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

#region Server Communication Models
[Serializable]
public class JackpotOpenRequest
{
  public string type = "JACKPOT_OPEN";
  public JackpotOpenPayload payload = new JackpotOpenPayload();
}

[Serializable]
public class JackpotOpenPayload
{
  public string tier;
}
[Serializable]
public class InitData
{
  public string id = "initData";
  public ServerGameData gameData;
  public ServerFeatures features;
  public ServerUIData uiData;
  public ServerPlayer player;
  public JackpotData jackpotData;
}
[Serializable]
public class JackpotData
{
  public JackpotValues values;

}

[Serializable]
public class JackpotValues
{
  public string miniJackpot;
  public string minorJackpot;
  public string majorJackpot;
  public string grandJackpot;
}

[Serializable]
public class JackpotSyncData
{
  public string gameId;
  public JackpotValues values;
}

[Serializable]
public class ServerGameData
{
  public List<List<int>> lines;
  public List<double> bets;

  /// <summary>
  /// Lines per spin — total stake is bet x this. Rich Piggies init does NOT send it, so the
  /// default stands and matches the 25 fixed paylines.
  /// </summary>
  // public double creditDivisor = 25;
  public double creditDivisor = 0;

  public int totalLines;
}

[Serializable]
public class ServerFeatures
{
  public Mystery mystery;
  public FreeGames freeGames;
  public DoubleReward doubleReward;
  public ReplicaReels replicaReels;
  public HoldAndRespin holdAndRespin;


  /// <summary>Minimum symbols on adjacent reels from the leftmost reel for a line to pay.</summary>
  public int minMatchCount;

  // Live state — carried so nothing is lost; nothing reads these yet.

  /// <summary>
  /// Features currently running for this player. Init sends an array (empty when idle);
  /// the spin payload sends a single string, so the converter accepts both.
  /// </summary>
  [JsonConverter(typeof(StringOrArrayConverter))]
  public List<string> activeFeature;
  public bool treasureHuntActive;

  public int freeSpinsRemaining;
  public ServerMeters meters;
}

/// <summary>
/// Reads a JSON field that may be a string, an array of strings, or null into a
/// <see cref="List{String}"/>. The server has shipped <c>activeFeature</c> as all three.
/// </summary>
public class StringOrArrayConverter : JsonConverter
{
  public override bool CanConvert(Type objectType) => objectType == typeof(List<string>);

  public override object ReadJson(JsonReader reader, Type objectType, object existingValue,
                                  JsonSerializer serializer)
  {
    switch (reader.TokenType)
    {
      case JsonToken.Null:
        return null;
      case JsonToken.StartArray:
        return serializer.Deserialize<List<string>>(reader);
      default:
        var single = reader.Value?.ToString();
        return string.IsNullOrEmpty(single) ? new List<string>() : new List<string> { single };
    }
  }

  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    serializer.Serialize(writer, value);
  }
}






/// <summary>The three persistent meters. Blue = free spins, red = wilds, yellow = jackpots.</summary>
[Serializable]
public class ServerMeters
{
  public int blue;
  public int red;
  public Dictionary<string, double> yellow;
}

[Serializable]
public class ExtraSpinsData
{
  [JsonProperty("2")] public int _2; // Keep for safety/compatibility with UI
  [JsonProperty("3")] public int _3;
  [JsonProperty("4")] public int _4;
  [JsonProperty("5")] public int _5;
}

[Serializable]
public class ServerUIData
{
  public PaylineData paylines;
}

[Serializable]
public class PaylineData
{
  public List<ServerSymbolInfo> symbols;
}

[Serializable]
public class ServerSymbolInfo
{
  public int id;
  public string name;
  public string description;

  /// <summary>
  /// Payout keyed by match count: { "3": 20, "4": 125, "5": 200 }. The jackpot symbols
  /// (ids 15-20) carry a single "1" key instead, since they pay on one symbol.
  /// Symbols with no payout at all (Wild, Mystery, the coins) send no key.
  /// </summary>
  public Dictionary<string, double> payout;
  public List<double> multiplier;
}


[Serializable]
public class ServerPlayer
{
  public double balance;
}

// ============================================================================
// FIXED: Server Response Models - Must match actual server JSON structure
// ============================================================================

[Serializable]
public class ServerSpinResponse
{
  public string id = "ResultData";
  public bool? success;
  public List<List<string>> matrix; // Root level matrix sent by server
  public ServerPlayerBalance player;
  public ServerPayload payload;
  public ServerScatter scatter;
  public TreasureHuntData treasureHunt;
}

[Serializable]
public class ServerPlayerBalance
{
  public double? balance; // Nullable because server sends null
}

[Serializable]
public class BonusPosition
{
  public int row;
  public int col;
}

[Serializable]
public class TreasureHuntData
{
  public bool triggered;
  [NonSerialized] public bool isReconnect;
  public int bonusCount;
  public int markerPosition;
  public int diceRoll;
  public int markerSteps;
  public double winAmount;
  public List<BonusPosition> positions;

  public int dice;
  public int previousPosition;
  public int currentPosition;
  public int finalPosition;
  public int tileIndex;
  public string tileType;
  public string wheelPrize;
  public int diceThrows;
  public double coinWin;
  public int chancesRemaining;
  public int landsRemaining;
  public double totalBonusWin;
  public double currentWinning;
  public bool isOver;
  public bool speedBoostActive;
  public int boostSteps;
  public int boostedTileIndex;
  public string boostedTileType;
  public List<int> usedTileIndexes;
}
[Serializable]
public class BonusRequest
{
  public string type = "BONUS";
  public BonusPayload payload;
}

[Serializable]
public class BonusPayload
{
  public int betIndex;
}

[Serializable]
public class BonusResultData
{
  public string id;
  public bool success;
  public ServerPlayerBalance player;
  public BonusResultPayload payload;
}

[Serializable]
public class BonusResultPayload
{
  public int dice;
  public int previousPosition;
  public int currentPosition;
  public int finalPosition;
  public int tileIndex;
  public string tileType;
  public string wheelPrize;
  public int diceThrows;
  public double coinWin;
  public int chancesRemaining;
  public int landsRemaining;
  public double totalBonusWin;
  public bool isOver;
  public double currentWinning;
  public bool speedBoostActive;
  public int boostSteps;
  public int boostedTileIndex;
  public string boostedTileType;
  public List<int> usedTileIndexes;
  [NonSerialized, JsonProperty("treasureHunt")] public BonusResultPayload treasureHunt;
}

[Serializable]
public class ServerPayload
{
  public List<List<int>> matrix;
  public double winAmount;
  public double? grandTotalWin;
  public double? totalWin;

  /// <summary>One entry per winning payline. Empty on a losing spin.</summary>
  public List<ServerLineWin> lineWins;

  /// <summary>Mystery tiles that opened this spin, as [row, col].</summary>
  public List<ServerMysteryReveal> mysteryReveals;

  /// <summary>Coins stamped on top of a landed cell. Drives the coin flight beat.</summary>
  public List<ServerCoinOverlay> coinOverlays;

  /// <summary>Populated only when a jackpot tier's meter filled and paid out.</summary>
  public List<ServerJackpotWin> jackpotWin;

  /// <summary>e.g. ["bluePig"] on a trigger spin, ["jackpot_Grand"] on a jackpot award.</summary>
  public List<string> triggeredFeatures;

  /// <summary>
  /// Features running while a free-spin round is live — "blue" / "yellow" / "red";
  /// empty or null in the base game. Same shape as the init block's field.
  /// </summary>
  [JsonConverter(typeof(StringOrArrayConverter))]
  public List<string> activeFeature;
  public int freeSpinsRemaining;
  public int? freespinCount;
  public bool isFreeSpinTriggered;

  /// <summary>
  /// Coins collected per jackpot tier during Yellow free spins, against the tier's space
  /// count. Present only while activeFeature is "yellow". Parsed; not rendered yet.
  /// </summary>
  public Dictionary<string, int> yellowFSCollections;

  /// <summary>Meter values AFTER this spin. The client diffs these to attribute coins.</summary>
  public ServerMeters meters;
  public ServerScatter scatter;
  public TreasureHuntData treasureHunt;
  public bool treasureHuntActive;
  public bool bonusTriggered;
  public bool isBonusTriggered;

  public bool isHoldAndSpin;
  public int respinsRemaining;
  public bool doubleRewardTriggered;
  public List<BonusPosition> allLockedPositions;
  public bool isFreeSpins;
  public bool replicaReelsTriggered;
  public List<int> replicaReelIndices;
}

[Serializable]
public class ServerScatter
{
  public bool freeGamesTriggered;
  public int spinsAwarded;
}

/// <summary>
/// A coin stamped on a landed cell. Per BackendResponses.md section 4 these may arrive
/// with or without a matching entry in <see cref="ServerPayload.mysteryReveals"/> — a coin
/// on a Mystery cell stays hidden until that locker opens, one on a plain cell is visible
/// as soon as the column parks.
/// </summary>
[Serializable]
public class ServerCoinOverlay
{
  /// <summary>[row, col] of the cell the coin sits on.</summary>
  public List<int> position;

  /// <summary>"BlueCoin" / "YellowCoin" / "RedCoin".</summary>
  public string coin;

  /// <summary>Symbol id, 12-14. Authoritative; <see cref="coin"/> is the readable form.</summary>
  public int coinId;

  /// <summary>
  /// What this coin DID: "added_to_meter" fed its meter, "triggered" fed the Free Spins
  /// trigger instead. The distinction cannot be recovered from the meter diff — a triggering
  /// coin moves no meter and looks identical to one the server rolled no award for — so
  /// without this field the client has to fall back to guessing (see CoinPlanBuilder).
  /// </summary>
  public string action;

  /// <summary>
  /// Blue / Red only: the meter's ABSOLUTE value once this coin has landed. Note the
  /// asymmetry with <see cref="jackpotMultiplierAdded"/>, which is a delta.
  /// </summary>
  public int? meterValueAfter;

  /// <summary>
  /// Yellow only: which jackpot tier this coin fed — "Mega", "Grand", "Major", "Maxi",
  /// "Minor" or "Mini". CASE-SENSITIVE; it keys straight into the meters dictionary.
  /// </summary>
  public string addedToJackpot;

  /// <summary>
  /// Yellow only: how much was added to <see cref="addedToJackpot"/>. A DELTA, not the value
  /// after — the client accumulates it onto the tier's current multiplier.
  /// </summary>
  public double? jackpotMultiplierAdded;
}

[Serializable]
public class ServerJackpotWin
{
  public int symbolId;
  public string symbolName;
  public double winAmount;

  /// <summary>[row, col] of the cell that completed the tier.</summary>
  public List<int> position;
}

/// <summary>
/// One winning payline. <see cref="lineIndex"/> is a REAL index into
/// GameConfig.paylines — unlike the CNY ways-wins path, which produced a synthetic
/// incrementing id.
/// </summary>
[Serializable]
public class ServerLineWin
{
  public int lineIndex;
  public int symbolId;
  public string symbolName;
  public int matchCount;

  /// <summary>Paytable value in credits for this match count.</summary>
  public double payout;

  /// <summary>Cash won on this line (payout x bet).</summary>
  public double winAmount;

  // Backend sends winInCash and winInCredits in spinResult payload:
  public double winInCash;
  public double winInCredits;
  public double basePayout;

  /// <summary>
  /// Winning cells as "row,col" strings, ordered left-to-right from the leftmost reel:
  /// [ "0,0", "0,1", "0,2" ]. NOTE the row-first order — the client's resultMatrix is
  /// the other way round (column-major).
  /// </summary>
  public object positions;
  public object matchedPositions;
}

[Serializable]
public class ServerMysteryReveal
{
  /// <summary>[row, col] of the Mystery tile that was revealed.</summary>
  public List<int> position;
  public int revealedSymbolId;
  public string revealedSymbolName;
}

// ============================================================================
// Client-Side Spin Request
// ============================================================================

[Serializable]
public class SpinRequest
{
  public string type = "SPIN";
  public SpinPayload payload;
}

[Serializable]
public class SpinPayload
{
  public int betIndex;
  public bool isFreeSpin;
}




#endregion

#region Game Configuration (Client Side Converted)

[Serializable]
public class GameConfig
{
  public InitData initData;
  public Root rootData;
  public string gameId;
  public string gameName;
  public int reelCount = 5;
  public int rowCount = 3;

  public int symbolCount = 0;
  public int wildSymbolId = -1;
  public int scatterSymbolId = -1;
  public int bonusSymbolId = -1; // For Treasure Hunt Bonus
  public int mysterySymbolId = -1;
  public int blankSymbolId = -1;

  public int ways = 10;
  public bool isSpecial = true;
  public bool platformJackpot = true;
  public List<int> linesCount;
  public int paylineCount = 10;
  public List<List<int>> paylines;
  public List<double> availableBets;
  public List<SymbolInfo> symbols;

  // Minimum symbols on adjacent reels from the leftmost reel for a line to pay.
  public int minMatchCount = 3;

  public int betMultiplier = 1;      // CNY is cash-bet based, multiplier default is 1
  public double creditDivisor = 25;  // Credit divisor sent in initData
  public int maxWinMultiplier = 10000;
  public int minWinMultiplier = 10;
  public int initialFreeSpins = 7;
  public ExtraSpinsData extraSpinsData; // Keep to avoid compilation error in UI

  /// <summary>
  /// The raw init "features" block — pig meter configuration plus the live meter state.
  /// Carried verbatim; the meters / jackpot / Mystery presentation that reads it is still
  /// to be built.
  /// </summary>
  public ServerFeatures features;
  public LockConfig lockConfig;
  public WaysConfig waysConfig;
  public WildConfig wildConfig;
  public BonusConfig bonusConfig;
  public MysteryConfig mysteryConfig;
  public PaylineConfig paylineConfig;
  public ReplicaReelsConfig replicaReelsConfig;
}

[Serializable]
public class SymbolInfo
{
  public int id;
  public string name;
  public string group;

  /// <summary>
  /// Server-authored blurb. Only the non-paying symbols (Wild, Mystery, the coins) ship
  /// one; the paying symbols send an empty string and show their payout rows instead.
  /// </summary>
  public string description;

  /// <summary>Payouts ordered by match count DESCENDING — index 0 is the longest run.</summary>
  public List<double> multipliers;

  /// <summary>
  /// Match count for each entry in <see cref="multipliers"/>, same order. Usually 5/4/3,
  /// but the jackpot symbols pay on a single symbol so theirs is just { 1 }.
  /// </summary>
  public List<int> matchCounts;

  public bool isWild;
  public bool isScatter;
  public bool isBlank;
  public int wildMultiplier = 1;
  public int minMatch;
  public ReelsInstance reelsInstance;
}

#endregion

#region Player & Game State (Client Side)

[Serializable]
public class PlayerData
{
  public double balance;
  public int currentBetIndex;
}

[Serializable]
public class SpinResult
{
  public List<List<int>> resultMatrix;  // Client uses int matrix
  public double winAmount;
  public double grandTotalWin;
  public List<WinLine> winLines;

  // Mystery tiles that opened this spin. resultMatrix already holds the REVEALED symbol at
  // each of these positions — this list only says which cells were behind a locker, so the
  // client can cover them and play the reveal.
  public List<ServerMysteryReveal> mysteryReveals;

  // Coins stamped on landed cells this spin, in server order. The order matters: the
  // client attributes meter movement to coins by walking this list against the meter diff.
  public List<ServerCoinOverlay> coinOverlays;

  // Meter values AFTER this spin, server-authoritative. Diffed against the client's cached
  // snapshot to work out which coin moved which meter and by how much.
  public ServerMeters meters;

  public List<ServerJackpotWin> jackpotWins;
  public List<string> triggeredFeatures;
  public List<string> activeFeature;
  public Dictionary<string, int> yellowFSCollections;

  public PlayerData playerData;
  public ServerScatter scatter;
  public FreeSpinData freeSpinData;
  public ScatterData scatterData;
  public OverlayScatterData overlayScatterData; // Keep for safety/UI compilation
  public TreasureHuntData treasureHuntData;
  public bool treasureHuntActive;
  public Dictionary<string, int> stickyWilds;  // Keep for safety/UI compilation

  // Server-authoritative free spin state
  public int serverSpinsRemaining;
  public int serverSpinsUsed;
  public int serverTotalSpins;
  public double serverTotalRoundWin;
  public bool isRoundOver;
  public bool hasServerTotalRoundWin;

  public List<BonusPosition> holdLocks;
  public int respinsRemaining;
  public bool doubleRewardTriggered;
  public bool replicaReelsTriggered;
  public List<int> replicaReelIndices;
}

[Serializable]
public class WinLine
{
  public int lineId;
  public int symbolId;
  public List<int> positions;  // Flat list: [row * 5 + col]
  public double winAmount;
}

[Serializable]
public class FreeSpinData
{
  public bool isTriggered;
  public int spinsAwarded;
  public int remainingSpins;
  public bool isBought;
}

[Serializable]
public class ScatterData
{
  public bool isTriggered;
  public int scatterCount;
  public double winAmount;
}

[Serializable]
public class OverlayScatterData
{
  public bool isTriggered;
  public int count;
  public int extraSpins;
  public List<List<int>> positions;
}

#endregion

#region Platform Communication

[Serializable]
public class AuthData
{
  public string token;
  public string socketURL;
  public string nameSpace;
}

#endregion

#region Enums

public enum GameState
{
  Initializing,
  Idle,
  Spinning,
  Stopping,
  ShowingWin,
  FreeSpinMode
}

public enum SpinSpeed
{
  Normal,
  Turbo,
  QuickSpin
}

#endregion

#region Helper Classes for Conversion

/// <summary>
/// Converts server data to client GameConfig
/// </summary>
public static class InitDataConverter
{
  internal static GameConfig ConvertToGameConfig(InitData serverData)
  {
    int lineCount = (serverData.gameData?.lines != null && serverData.gameData.lines.Count > 0)
        ? serverData.gameData.lines.Count
        : (serverData.gameData != null && serverData.gameData.totalLines > 0 ? serverData.gameData.totalLines : 10);

    var config = new GameConfig
    {
      reelCount = DeriveReelCount(serverData.gameData),
      rowCount = DeriveRowCount(serverData.gameData),
      symbolCount = serverData.uiData?.paylines?.symbols != null ? serverData.uiData.paylines.symbols.Count : 0,
      paylineCount = lineCount,
      paylines = serverData.gameData?.lines,
      availableBets = serverData.gameData?.bets,
      creditDivisor = (serverData.gameData != null && serverData.gameData.creditDivisor > 0) ? serverData.gameData.creditDivisor : lineCount,
      symbols = new List<SymbolInfo>(),
      initData = serverData
    };

    if (serverData.features?.freeGames != null)
    {
      config.bonusSymbolId = serverData.features.freeGames.symbolId;
      if (serverData.features.freeGames.freeGamesAwards != null && serverData.features.freeGames.freeGamesAwards._3 > 0)
        config.initialFreeSpins = serverData.features.freeGames.freeGamesAwards._3;
    }

    if (serverData.features?.mystery != null)
    {
      config.mysterySymbolId = serverData.features.mystery.symbolId;
    }
    else if (serverData.features?.holdAndRespin != null)
    {
      config.mysterySymbolId = serverData.features.holdAndRespin.triggerSymbolId;
    }

    if (serverData.uiData?.paylines?.symbols != null)
    {
      int baseMatch = (serverData.features != null && serverData.features.minMatchCount > 0)
          ? serverData.features.minMatchCount : 3;
      foreach (var serverSymbol in serverData.uiData.paylines.symbols)
      {
        string nameLower = (serverSymbol.name ?? "").ToLower();

        bool isWild = nameLower.Contains("wild");
        bool isScatter = nameLower.Contains("scatter");
        bool isBlank = nameLower.Contains("blank");

        if (isWild && config.wildSymbolId == -1) config.wildSymbolId = serverSymbol.id;
        if (isScatter && config.scatterSymbolId == -1) config.scatterSymbolId = serverSymbol.id;
        if (isBlank && config.blankSymbolId == -1) config.blankSymbolId = serverSymbol.id;

        var symbolInfo = new SymbolInfo
        {
          id = serverSymbol.id,
          name = serverSymbol.name,
          description = serverSymbol.description,
          multipliers = new List<double>(),
          matchCounts = new List<int>(),
          isWild = isWild,
          isScatter = isScatter,
          isBlank = isBlank,
          minMatch = baseMatch
        };

        // payout arrives keyed by match count — { "3": 20, "4": 125, "5": 200 }
        if (serverSymbol.payout != null && serverSymbol.payout.Count > 0)
        {
          var entries = new List<KeyValuePair<int, double>>();
          foreach (var kv in serverSymbol.payout)
          {
            if (int.TryParse(kv.Key, out int matchCount))
              entries.Add(new KeyValuePair<int, double>(matchCount, kv.Value));
            else
              UnityEngine.Debug.LogError($"[InitDataConverter] Symbol '{serverSymbol.name}' has a non-numeric payout key '{kv.Key}'.");
          }
          entries.Sort((a, b) => b.Key.CompareTo(a.Key));

          foreach (var entry in entries)
          {
            symbolInfo.matchCounts.Add(entry.Key);
            symbolInfo.multipliers.Add(entry.Value);
          }

          if (entries.Count > 0) symbolInfo.minMatch = entries[entries.Count - 1].Key;
        }
        else if (serverSymbol.multiplier != null && serverSymbol.multiplier.Count > 0)
        {
          for (int i = serverSymbol.multiplier.Count - 1; i >= 0; i--)
          {
            if (serverSymbol.multiplier[i] <= 0) continue;
            symbolInfo.matchCounts.Add(baseMatch + i);
            symbolInfo.multipliers.Add(serverSymbol.multiplier[i]);
          }
          if (symbolInfo.matchCounts.Count > 0)
            symbolInfo.minMatch = symbolInfo.matchCounts[symbolInfo.matchCounts.Count - 1];
        }
        else
        {
          var defaultPayout = GetTreasureCatsDefaultPayout(serverSymbol.id);
          if (defaultPayout != null)
          {
            foreach (var entry in defaultPayout)
            {
              symbolInfo.matchCounts.Add(entry.Key);
              symbolInfo.multipliers.Add(entry.Value);
            }
            if (symbolInfo.matchCounts.Count > 0)
              symbolInfo.minMatch = symbolInfo.matchCounts[symbolInfo.matchCounts.Count - 1];
          }
        }
        config.symbols.Add(symbolInfo);
      }
    }

    if (serverData.features != null)
    {
      if (serverData.features.minMatchCount > 0)
        config.minMatchCount = serverData.features.minMatchCount;

      config.features = serverData.features;
    }

    if (config.features == null)
    {
      config.features = new ServerFeatures();
    }

    return config;
  }
  internal static GameConfig ConvertToGameConfig(Root root)
  {
      if (root == null) return new GameConfig();

      int lineCount = (root.paylineConfig?.patterns != null && root.paylineConfig.patterns.Count > 0)
          ? root.paylineConfig.patterns.Count
          : (root.paylineConfig != null && root.paylineConfig.linesCount > 0
              ? root.paylineConfig.linesCount
              : (root.linesCount != null && root.linesCount.Count > 0
                  ? root.linesCount[0]
                  : (root.ways > 0 ? root.ways : 10)));

      var config = new GameConfig
      {
          gameId = root.id,
          gameName = root.name,
          ways = root.ways,
          isSpecial = root.isSpecial,
          platformJackpot = root.platformJackpot,
          linesCount = root.linesCount,
          reelCount = (root.paylineConfig != null && root.paylineConfig.reelCount > 0)
              ? root.paylineConfig.reelCount
              : (root.matrix != null && root.matrix.x > 0
                  ? root.matrix.x
                  : (root.waysConfig != null && root.waysConfig.reelCount > 0 ? root.waysConfig.reelCount : 5)),
          rowCount = (root.paylineConfig != null && root.paylineConfig.rows > 0)
              ? root.paylineConfig.rows
              : (root.matrix != null && root.matrix.y > 0
                  ? root.matrix.y
                  : (root.waysConfig != null && root.waysConfig.rows > 0 ? root.waysConfig.rows : 3)),
          symbolCount = root.symbols != null ? root.symbols.Count : 0,
          paylineCount = lineCount,
          paylines = root.paylineConfig?.patterns,
          availableBets = root.bets,
          creditDivisor = root.creditDivisor > 0 ? root.creditDivisor : 25,
          minMatchCount = (root.waysConfig != null && root.waysConfig.minimumReels > 0) ? root.waysConfig.minimumReels : 3,
          symbols = new List<SymbolInfo>(),
          lockConfig = root.lockConfig,
          waysConfig = root.waysConfig,
          wildConfig = root.wildConfig,
          bonusConfig = root.bonusConfig,
          mysteryConfig = root.mysteryConfig,
          paylineConfig = root.paylineConfig,
          replicaReelsConfig = root.replicaReelsConfig,
          rootData = root
      };

      if (root.wildConfig != null && root.wildConfig.enabled && root.wildConfig.symbolId != null &&
          int.TryParse(root.wildConfig.symbolId.ToString(), out int parsedWildId))
      {
          config.wildSymbolId = parsedWildId;
      }

      if (root.features?.freeGames != null)
      {
          config.bonusSymbolId = root.features.freeGames.symbolId;
          if (root.features.freeGames.freeGamesAwards != null && root.features.freeGames.freeGamesAwards._3 > 0)
              config.initialFreeSpins = root.features.freeGames.freeGamesAwards._3;
      }
      else if (root.bonusConfig != null && root.bonusConfig.enabled)
      {
          config.bonusSymbolId = root.bonusConfig.symbolId;
          if (root.bonusConfig.awards != null && root.bonusConfig.awards._3 > 0)
              config.initialFreeSpins = root.bonusConfig.awards._3;
      }

      if (root.features?.mystery != null)
          config.mysterySymbolId = root.features.mystery.symbolId;
      else if (root.mysteryConfig != null && root.mysteryConfig.enabled)
          config.mysterySymbolId = root.mysteryConfig.symbolId;
      else if (root.features?.holdAndRespin != null)
          config.mysterySymbolId = root.features.holdAndRespin.triggerSymbolId;

      if (root.features != null)
      {
          config.features = new ServerFeatures
          {
              mystery = root.features.mystery,
              freeGames = root.features.freeGames,
              doubleReward = root.features.doubleReward,
              replicaReels = root.features.replicaReels,
              holdAndRespin = root.features.holdAndRespin,
              minMatchCount = config.minMatchCount
          };
      }
      else
      {
          config.features = new ServerFeatures();
      }

      if (root.symbols != null)
      {
          foreach (var sym in root.symbols)
          {
              string nameLower = (sym.name ?? "").ToLower();
              string groupLower = (sym.group ?? "").ToLower();
              bool isWild = (config.wildSymbolId >= 0 && sym.id == config.wildSymbolId) || nameLower.Contains("wild");
              bool isScatter = nameLower.Contains("scatter");
              bool isBlank = groupLower.Contains("blank") || nameLower.Contains("blank");
              if (isWild && config.wildSymbolId == -1) config.wildSymbolId = sym.id;
              if (isScatter && config.scatterSymbolId == -1) config.scatterSymbolId = sym.id;
              if (isBlank && config.blankSymbolId == -1) config.blankSymbolId = sym.id;

              var symInfo = new SymbolInfo
              {
                  id = sym.id,
                  name = sym.name,
                  group = sym.group,
                  multipliers = new List<double>(),
                  matchCounts = new List<int>(),
                  isWild = isWild,
                  isScatter = isScatter,
                  isBlank = isBlank,
                  minMatch = sym.minMatch,
                  reelsInstance = sym.reelsInstance
              };
              if (sym.payout != null && sym.payout.Exists(p => p > 0))
              {
                  int baseMatch = sym.minMatch > 0 ? sym.minMatch : 3;
                  for (int i = sym.payout.Count - 1; i >= 0; i--)
                  {
                      if (sym.payout[i] <= 0) continue;
                      symInfo.matchCounts.Add(baseMatch + i);
                      symInfo.multipliers.Add(sym.payout[i]);
                  }
              }
              else if (sym.payout == null || sym.payout.Count == 0)
              {
                  var defaultPayout = GetTreasureCatsDefaultPayout(sym.id);
                  if (defaultPayout != null)
                  {
                      foreach (var entry in defaultPayout)
                      {
                          symInfo.matchCounts.Add(entry.Key);
                          symInfo.multipliers.Add(entry.Value);
                      }
                      if (symInfo.matchCounts.Count > 0)
                          symInfo.minMatch = symInfo.matchCounts[symInfo.matchCounts.Count - 1];
                  }
              }
              config.symbols.Add(symInfo);
          }
      }

      return config;
  }

  public static List<KeyValuePair<int, double>> GetTreasureCatsDefaultPayout(int symbolId)
  {
    switch (symbolId)
    {
      case 0: // Diamond
        return new List<KeyValuePair<int, double>>
        {
          new KeyValuePair<int, double>(5, 200),
          new KeyValuePair<int, double>(4, 100),
          new KeyValuePair<int, double>(3, 50)
        };
      case 1: // Blue7
        return new List<KeyValuePair<int, double>>
        {
          new KeyValuePair<int, double>(5, 50),
          new KeyValuePair<int, double>(4, 25),
          new KeyValuePair<int, double>(3, 10)
        };
      case 2: // Red7
        return new List<KeyValuePair<int, double>>
        {
          new KeyValuePair<int, double>(5, 40),
          new KeyValuePair<int, double>(4, 20),
          new KeyValuePair<int, double>(3, 10)
        };
      case 3: // Green7
        return new List<KeyValuePair<int, double>>
        {
          new KeyValuePair<int, double>(5, 30),
          new KeyValuePair<int, double>(4, 15),
          new KeyValuePair<int, double>(3, 10)
        };
      case 4: // TripleBAR
        return new List<KeyValuePair<int, double>>
        {
          new KeyValuePair<int, double>(5, 25),
          new KeyValuePair<int, double>(4, 12),
          new KeyValuePair<int, double>(3, 5)
        };
      case 5: // DoubleBAR
        return new List<KeyValuePair<int, double>>
        {
          new KeyValuePair<int, double>(5, 20),
          new KeyValuePair<int, double>(4, 10),
          new KeyValuePair<int, double>(3, 5)
        };
      case 6: // SingleBAR
        return new List<KeyValuePair<int, double>>
        {
          new KeyValuePair<int, double>(5, 15),
          new KeyValuePair<int, double>(4, 8),
          new KeyValuePair<int, double>(3, 5)
        };
      default: // 7 (Bonus), 8 (Mystery), 9 (purpleBlank)
        return null;
    }
  }

  internal static bool IsValidBalance(double value)
  {
    return !double.IsNaN(value) && !double.IsInfinity(value) && value >= 0;
  }

  private static double? ValidOrNull(double? value) => value.HasValue && IsValidBalance(value.Value) ? value : null;
  /// <summary>Columns: the width of a payline, else 5.</summary>
  private static int DeriveReelCount(ServerGameData gameData)
  {
    if (gameData?.lines != null && gameData.lines.Count > 0 && gameData.lines[0] != null)
      return gameData.lines[0].Count;
    return 5;
  }

  /// <summary>
  /// Rows: one past the highest row index any payline touches — 3 for Rich Piggies, whose
  /// lines only ever name rows 0/1/2. Replaces the old
  /// "totalLines == 243 ? 3 : 1024 ? 4 : 3" guess, which returned 3 for a 25-line game
  /// only by falling through to its default branch.
  /// </summary>
  private static int DeriveRowCount(ServerGameData gameData)
  {
    int maxRow = -1;
    if (gameData?.lines != null)
    {
      foreach (var line in gameData.lines)
      {
        if (line == null) continue;
        foreach (int row in line) if (row > maxRow) maxRow = row;
      }
    }
    return maxRow >= 0 ? maxRow + 1 : 3;
  }

  internal static PlayerData ConvertToPlayerData(ServerPlayer serverPlayer, int defaultBetIndex = 0)
  {
    return new PlayerData
    {
      // balance = serverPlayer.balance,
      balance = ValidOrNull(serverPlayer?.balance) ?? 0,
      currentBetIndex = defaultBetIndex
    };
  }

  /// <summary>
  /// Converts server response to client SpinResult
  /// </summary>
  internal static SpinResult ConvertServerResponseToSpinResult(ServerSpinResponse serverResponse, double currentBalance, double betAmount, GameConfig gameConfig, bool isFreeSpin = false)
  {
    var payload = serverResponse.payload;

    double winAmountVal = ValidOrNull(payload?.winAmount) ?? 0;
    double? serverTotalWin = ValidOrNull(payload?.grandTotalWin) ?? ValidOrNull(payload?.totalWin);
    double resolvedGrandTotalWin = serverTotalWin ?? winAmountVal;
    // double totalPay = (gameConfig != null && gameConfig.creditDivisor > 0) ? betAmount * gameConfig.creditDivisor : betAmount * 25;
    double totalPay = (gameConfig != null && gameConfig.creditDivisor > 0)
        ? betAmount * gameConfig.creditDivisor
        : betAmount * (gameConfig != null && gameConfig.paylineCount > 0 ? gameConfig.paylineCount : 20);
    double newBalance = ValidOrNull(serverResponse.player?.balance)
        ?? CalculateNewBalance(currentBalance, isFreeSpin ? 0 : totalPay, winAmountVal);

    var holdCfg = gameConfig?.features?.holdAndRespin;
    var lockCfg = gameConfig?.lockConfig;
    var doubleCfg = gameConfig?.features?.doubleReward;

    bool holdEnabled = (holdCfg != null && holdCfg.enabled) || (lockCfg != null && lockCfg.enabled);
    if (holdCfg != null && !holdCfg.enabled) holdEnabled = false;
    if (lockCfg != null && !lockCfg.enabled) holdEnabled = false;

    bool doubleRewardEnabled = doubleCfg != null && doubleCfg.enabled;
    bool doubleRewardActive = doubleRewardEnabled && payload != null && payload.doubleRewardTriggered;
    bool doubleBlocksHold = doubleRewardEnabled
        && (doubleCfg.holdAndRespinDisabled || (holdCfg != null && holdCfg.doubleRewardBlocksFeature));
    bool blockedByDoubleReward = doubleBlocksHold && doubleRewardActive;

    bool stopOnFull = holdCfg?.endConditions != null
        ? holdCfg.endConditions.Contains("SCREEN_FULL_OF_LOCKS")
        : (lockCfg == null || lockCfg.stopWhenScreenFull);
    bool stopOnNoNewLock = holdCfg?.endConditions != null
        ? holdCfg.endConditions.Contains("NO_NEW_LOCK")
        : (lockCfg == null || lockCfg.stopWhenNoNewLock);

    int reelCount = gameConfig != null && gameConfig.reelCount > 0 ? gameConfig.reelCount : 5;
    int rowCount = gameConfig != null && gameConfig.rowCount > 0 ? gameConfig.rowCount : 3;
    int totalCells = reelCount * rowCount;
    bool screenFull = stopOnFull && payload?.allLockedPositions != null && payload.allLockedPositions.Count >= totalCells;
    bool noRespinsLeft = stopOnNoNewLock && payload != null && payload.respinsRemaining <= 0;

    List<BonusPosition> resolvedHoldLocks = null;
    if (holdEnabled && payload != null && payload.isHoldAndSpin && !blockedByDoubleReward && !screenFull && !noRespinsLeft)
    {
      if (payload.allLockedPositions != null && payload.allLockedPositions.Count > 0)
      {
        resolvedHoldLocks = payload.allLockedPositions;
      }
      else
      {
        resolvedHoldLocks = new List<BonusPosition>();
        int initReel = holdCfg?.initialLockedPositions != null ? holdCfg.initialLockedPositions.reel
                     : (lockCfg?.initialLock != null ? lockCfg.initialLock.reel : -1);
        var initRows = holdCfg?.initialLockedPositions?.rows ?? lockCfg?.initialLock?.rows;
        if (initReel >= 0 && initRows != null)
          foreach (int r in initRows) resolvedHoldLocks.Add(new BonusPosition { row = r, col = initReel });
      }
    }

    var repCfg = gameConfig?.features?.replicaReels;
    var repRoot = gameConfig?.replicaReelsConfig;
    bool replicaEnabled = (repCfg?.enabled ?? repRoot?.enabled ?? false)
        && (repRoot == null || repRoot.enabled)
        && (gameConfig?.features?.freeGames == null || gameConfig.features.freeGames.replicaReelsEnabled);
    bool freeOnly = (repRoot?.freeGamesOnly ?? false)
        || (repCfg?.availableIn != null && repCfg.availableIn.Count > 0 && !repCfg.availableIn.Contains("BASE_GAME"));
    int minRep = Math.Max(1, repCfg?.minReels > 0 ? repCfg.minReels : (repRoot?.minReels ?? 2));
    int maxRep = repCfg?.maxReels > 0 ? repCfg.maxReels : (repRoot?.maxReels > 0 ? repRoot.maxReels : reelCount);

    List<int> resolvedReplicas = null;
    if (replicaEnabled && resolvedHoldLocks == null && !(payload?.isHoldAndSpin ?? false)
        && (!freeOnly || isFreeSpin || (payload?.isFreeSpins ?? false))
        && payload?.replicaReelsTriggered == true && payload.replicaReelIndices != null)
    {
      resolvedReplicas = payload.replicaReelIndices.Where(c => c >= 0 && c < reelCount).Distinct().OrderBy(c => c).ToList();
      if (resolvedReplicas.Count < minRep || resolvedReplicas.Count > maxRep) resolvedReplicas = null;
    }

    // int spinsRemaining = payload != null ? payload.freeSpinsRemaining : 0;
    // bool inFeature = payload?.activeFeature != null && payload.activeFeature.Count > 0;
    var scatterObj = payload?.scatter ?? serverResponse.scatter;
    int spinsRemaining = payload?.freeSpinsRemaining > 0
        ? payload.freeSpinsRemaining
        : Math.Max(0, payload?.freespinCount ?? 0);
    if (spinsRemaining == 0 && scatterObj != null &&
        (scatterObj.freeGamesTriggered || payload?.isFreeSpinTriggered == true))
    {
      spinsRemaining = scatterObj.spinsAwarded;
    }

    var result = new SpinResult
    {
      resultMatrix = ConvertReelsToMatrix(serverResponse.payload?.matrix, serverResponse.matrix, gameConfig),
      winAmount = winAmountVal,
      grandTotalWin = resolvedGrandTotalWin,
      winLines = ConvertLineWins(payload?.lineWins, gameConfig),

      // Carried verbatim — positions are [row, col] and index the SAME grid as resultMatrix,
      // which already contains the revealed symbol at each of them.
      mysteryReveals = payload?.mysteryReveals,
      coinOverlays = payload?.coinOverlays,

      // Meter state and feature signalling. meters is what the coin flight beat diffs
      // against its cached snapshot to decide which meter each coin moved.
      meters = payload?.meters,
      jackpotWins = payload?.jackpotWin,
      // treasureHuntData = payload?.treasureHunt ?? serverResponse.treasureHunt,
      // treasureHuntActive = (payload != null && (payload.treasureHuntActive || payload.bonusTriggered || payload.isBonusTriggered))
      //     || (serverResponse.treasureHunt != null && serverResponse.treasureHunt.triggered),
      triggeredFeatures = payload?.triggeredFeatures,
      activeFeature = payload?.activeFeature,
      yellowFSCollections = payload?.yellowFSCollections,

      playerData = new PlayerData
      {
        balance = newBalance,
        currentBetIndex = 0
      },

      // [CNY] Free-spin / scatter / feature payloads are re-authored once the piggy
      // trigger lands. Rich Piggies signals a feature through payload.activeFeature.
      // freeSpinData = null,
      // scatterData = null,
      // overlayScatterData = null,
      // stickyWilds = null,
      scatter = scatterObj,

      serverSpinsRemaining = spinsRemaining,
      serverSpinsUsed = 0,
      serverTotalSpins = scatterObj != null ? scatterObj.spinsAwarded : 0,
      serverTotalRoundWin = resolvedGrandTotalWin,
      isRoundOver = spinsRemaining <= 0,
      hasServerTotalRoundWin = serverTotalWin.HasValue,
      holdLocks = resolvedHoldLocks,
      respinsRemaining = payload != null ? payload.respinsRemaining : 0,
      doubleRewardTriggered = doubleRewardActive,
      replicaReelsTriggered = resolvedReplicas != null && resolvedReplicas.Count > 0,
      replicaReelIndices = resolvedReplicas
    };

    return result;
  }

  /// <summary>
  /// Flatten payload.lineWins into the client WinLine model.
  ///
  /// Server positions are "row,col" strings ordered left-to-right from the leftmost reel:
  /// [ "0,0", "0,1", "0,2" ]. The client encodes a cell as a row-major flat index,
  /// <c>flat = row * reelCount + col</c>, which SlotView.DecodeFlatIndex inverts.
  /// (SpinResult.resultMatrix is the other way round — column-major.)
  ///
  /// Order is preserved, so positions[0] is always the leftmost reel of the run.
  /// </summary>
  private static List<WinLine> ConvertLineWins(List<ServerLineWin> serverLineWins,GameConfig gameConfig)
  {
      var winLines = new List<WinLine>();

      if (serverLineWins == null)
          return winLines;

      int reelCount = gameConfig != null && gameConfig.reelCount > 0 ? gameConfig.reelCount : 5;
      int rowCount = gameConfig != null && gameConfig.rowCount > 0 ? gameConfig.rowCount : 3;

      foreach (var serverWin in serverLineWins)
      {
          if (serverWin == null)
              continue;

          var positions = new List<int>();

          var rawPositions = serverWin.matchedPositions ?? serverWin.positions;

          if (rawPositions is System.Collections.IEnumerable enumerable)
          {
              foreach (var item in enumerable)
              {
                  string cell = item.ToString();

                  if (item is Newtonsoft.Json.Linq.JObject obj && obj["row"] != null && obj["col"] != null)
                      cell = $"{obj["row"]},{obj["col"]}";
                  else if (item is Newtonsoft.Json.Linq.JArray arr && arr.Count >= 2)
                      cell = $"{arr[0]},{arr[1]}";

                  if (TryParseCell(cell, reelCount, rowCount, out int flatIndex))
                      positions.Add(flatIndex);
              }
          }

          if (positions.Count == 0)
              continue;

          winLines.Add(new WinLine
          {
              lineId = serverWin.lineIndex,
              symbolId = serverWin.symbolId,
              positions = positions,
              // Read line win from winInCash (preferred), winAmount, winInCredits, or payout:
              winAmount = serverWin.winInCash > 0 ? serverWin.winInCash
                        : serverWin.winAmount > 0 ? serverWin.winAmount
                        : serverWin.winInCredits > 0 ? serverWin.winInCredits
                        : serverWin.payout
          });
      }

      return winLines;
  }

  /// <summary>Parse a "row,col" cell into a row-major flat index. False on anything malformed.</summary>
  private static bool TryParseCell(string cell, int reelCount, int rowCount, out int flatIndex)
  {
    flatIndex = -1;
    if (string.IsNullOrEmpty(cell)) return false;

    int comma = cell.IndexOf(',');
    if (comma <= 0 || comma >= cell.Length - 1) return false;

    if (!int.TryParse(cell.Substring(0, comma).Trim(), out int row)) return false;
    if (!int.TryParse(cell.Substring(comma + 1).Trim(), out int col)) return false;

    if (row < 0 || row >= rowCount || col < 0 || col >= reelCount) return false;

    flatIndex = row * reelCount + col;
    return true;
  }

  /// <summary>
  /// Transpose the server's ROW-major matrix (3 rows x 5 cols) into the client's
  /// COLUMN-major resultMatrix[col][row], which is what SlotView indexes by reel.
  /// </summary>
  
  private static List<List<int>> ConvertReelsToMatrix(List<List<string>> serverMatrix, GameConfig gameConfig)
  {
    var sourceReels = serverMatrix;
    int rowCount = gameConfig != null ? gameConfig.rowCount : 3;

    if (sourceReels == null || sourceReels.Count == 0)
    {
      UnityEngine.Debug.LogError("Invalid server reels/matrix: sourceReels is null or empty");
      return GenerateDefaultMatrix(rowCount);
    }

    int totalRows = sourceReels.Count;
    int totalCols = sourceReels[0].Count;

    var matrix = new List<List<int>>();

    for (int col = 0; col < totalCols; col++)
    {
      var column = new List<int>();
      for (int row = 0; row < totalRows; row++)
      {
        if (col >= sourceReels[row].Count)
        {
          UnityEngine.Debug.LogError($"Invalid server data at row {row}, col {col}");
          column.Add(0);
          continue;
        }

        string symbolStr = sourceReels[row][col];
        if (!int.TryParse(symbolStr, out int symbolId))
        {
          UnityEngine.Debug.LogError($"Failed to parse symbol: {symbolStr}");
          column.Add(0);
          continue;
        }

        column.Add(symbolId);
      }
      matrix.Add(column);
    }

    return matrix;
  }
  private static List<List<int>> ConvertReelsToMatrix(List<List<int>> payloadMatrix, List<List<string>> rootMatrix, GameConfig gameConfig)
  {
    int rowCount = gameConfig != null ? gameConfig.rowCount : 3;
    if (payloadMatrix != null && payloadMatrix.Count > 0)
    {
      int totalRows = payloadMatrix.Count;
      int totalCols = payloadMatrix[0].Count;
      var matrix = new List<List<int>>();

      for (int col = 0; col < totalCols; col++)
      {
        var column = new List<int>();
        for (int row = 0; row < totalRows; row++)
        {
          column.Add(payloadMatrix[row][col]);
        }
        matrix.Add(column);
      }
      return matrix;
    }
    if (rootMatrix != null && rootMatrix.Count > 0)
    {
      int totalRows = rootMatrix.Count;
      int totalCols = rootMatrix[0].Count;
      var matrix = new List<List<int>>();

      for (int col = 0; col < totalCols; col++)
      {
        var column = new List<int>();
        for (int row = 0; row < totalRows; row++)
        {
          int.TryParse(rootMatrix[row][col], out int id);
          column.Add(id);
        }
        matrix.Add(column);
      }
      return matrix;
    }

    UnityEngine.Debug.LogError("Invalid server reels/matrix sourceReels is null or empty");
    return GenerateDefaultMatrix(rowCount);
  }
  private static List<List<int>> GenerateDefaultMatrix(int rowCount)
  {
    var matrix = new List<List<int>>();
    for (int col = 0; col < 5; col++)
    {
      var column = new List<int>();
      for (int row = 0; row < rowCount; row++)
      {
        column.Add(0);
      }
      matrix.Add(column);
    }
    return matrix;
  }

  private static double CalculateNewBalance(double currentBalance, double totalPay, double winAmount)
  {
    return Math.Max(0, (ValidOrNull(currentBalance) ?? 0) - (ValidOrNull(totalPay) ?? 0) + (ValidOrNull(winAmount) ?? 0));
  }
}

#endregion
