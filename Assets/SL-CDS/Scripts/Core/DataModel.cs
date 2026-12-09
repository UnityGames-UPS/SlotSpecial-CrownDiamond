using System;
using System.Collections.Generic;
using Newtonsoft.Json;
#region Server Communication Models

// Root deserialization class from server game:init payload
[Serializable]
public class Root
{
    public string id { get; set; }
    public List<double> bets { get; set; }
    public string name { get; set; }
    public int ways { get; set; }
    public Matrix matrix { get; set; }
    public List<Symbol> symbols { get; set; }
    public Features features { get; set; }
    public bool isSpecial { get; set; }
    public List<int> linesCount { get; set; }
    public LockConfig lockConfig { get; set; }
    public WaysConfig waysConfig { get; set; }
    public WildConfig wildConfig { get; set; }
    public BonusConfig bonusConfig { get; set; }
    public int creditDivisor { get; set; }
    public MysteryConfig mysteryConfig { get; set; }
    public PaylineConfig paylineConfig { get; set; }
    public bool platformJackpot { get; set; }
    public ReplicaReelsConfig replicaReelsConfig { get; set; }
}

[Serializable]
public class Features
{
    public Mystery mystery { get; set; }
    public FreeGames freeGames { get; set; }
    public DoubleReward doubleReward { get; set; }
    public ReplicaReels replicaReels { get; set; }
    public HoldAndRespin holdAndRespin { get; set; }
}

[Serializable]
public class FreeGames
{
    public bool enabled { get; set; }
    public int symbolId { get; set; }
    public int minTrigger { get; set; }
    public FreeGamesAwards freeGamesAwards { get; set; }
    public bool reel3Restricted { get; set; }
    public bool retriggerEnabled { get; set; }
    public int maxTotalFreeGames { get; set; }
    public bool replicaReelsEnabled { get; set; }
    public bool triggerOnWinningPayline { get; set; }
    public bool multiplePaylineAwardEnabled { get; set; }
}

[Serializable]
public class FreeGamesAwards
{
    [JsonProperty("3")]
    public int _3 { get; set; }

    [JsonProperty("4")]
    public int _4 { get; set; }

    [JsonProperty("5")]
    public int _5 { get; set; }
}

[Serializable]
public class Awards
{
    [JsonProperty("3")]
    public int _3 { get; set; }

    [JsonProperty("4")]
    public int _4 { get; set; }

    [JsonProperty("5")]
    public int _5 { get; set; }
}

[Serializable]
public class BonusConfig
{
    public Awards awards { get; set; }
    public bool enabled { get; set; }
    public int symbolId { get; set; }
    public string accumulationMode { get; set; }
    public string triggerCondition { get; set; }
    public bool multiplePaylineAccumulation { get; set; }
}

[Serializable]
public class DoubleReward
{
    public string applyTo { get; set; }
    public bool enabled { get; set; }
    public int multiplier { get; set; }
    public int sourceReel { get; set; }
    public int sourceCount { get; set; }
    public int sourceSymbolId { get; set; }
    public string triggerCondition { get; set; }
    public bool fullScreenRequired { get; set; }
    public bool holdAndRespinDisabled { get; set; }
}

[Serializable]
public class FullReel3Trigger
{
    public int reel { get; set; }
    public bool enabled { get; set; }
    public int requiredCount { get; set; }
}

[Serializable]
public class GoldReelCount
{
    public int max { get; set; }
    public int min { get; set; }
}

[Serializable]
public class HoldAndRespin
{
    public bool enabled { get; set; }
    public int triggerReel { get; set; }
    public int lockSymbolId { get; set; }
    public int triggerCount { get; set; }
    public List<string> endConditions { get; set; }
    public int triggerSymbolId { get; set; }
    public string triggerCondition { get; set; }
    public string continueCondition { get; set; }
    public bool evaluateWinsAtEnd { get; set; }
    public int initialRespinCount { get; set; }
    public int additionalRespinCount { get; set; }
    public InitialLockedPositions initialLockedPositions { get; set; }
    public bool doubleRewardBlocksFeature { get; set; }
    public bool additionalLockAwardsRespin { get; set; }
}

[Serializable]
public class InitialLock
{
    public int reel { get; set; }
    public List<int> rows { get; set; }
}

[Serializable]
public class InitialLockedPositions
{
    public int reel { get; set; }
    public List<int> rows { get; set; }
}

[Serializable]
public class LockConfig
{
    public bool enabled { get; set; }
    public int symbolId { get; set; }
    public InitialLock initialLock { get; set; }
    public int respinAward { get; set; }
    public bool stopWhenNoNewLock { get; set; }
    public bool stopWhenScreenFull { get; set; }
    public bool newLockAwardsRespin { get; set; }
}

[Serializable]
public class Matrix
{
    public int x { get; set; }
    public int y { get; set; }
}

[Serializable]
public class Mystery
{
    public bool enabled { get; set; }
    public int symbolId { get; set; }
    public List<int> targetSymbols { get; set; }
    public List<int> excludeSymbols { get; set; }
    public string transformTiming { get; set; }
    public bool randomTransformation { get; set; }
}

[Serializable]
public class MysteryConfig
{
    public bool enabled { get; set; }
    public int symbolId { get; set; }
    public bool randomTarget { get; set; }
    public List<int> excludeSymbols { get; set; }
    public List<int> eligibleSymbols { get; set; }
    public FullReel3Trigger fullReel3Trigger { get; set; }
    public bool transformAfterReelStop { get; set; }
}

[Serializable]
public class PaylineConfig
{
    public int rows { get; set; }
    public bool enabled { get; set; }
    public List<List<int>> patterns { get; set; }
    public int reelCount { get; set; }
    public int linesCount { get; set; }
    public bool adjacentPay { get; set; }
    public bool allowAnyStartingReel { get; set; }
}

[Serializable]
public class PaytableIndexByMatch
{
    [JsonProperty("3")]
    public int _3 { get; set; }

    [JsonProperty("4")]
    public int _4 { get; set; }

    [JsonProperty("5")]
    public int _5 { get; set; }
}

[Serializable]
public class ReelsInstance
{
    [JsonProperty("0")]
    public int _0 { get; set; }

    [JsonProperty("1")]
    public int _1 { get; set; }

    [JsonProperty("2")]
    public int _2 { get; set; }

    [JsonProperty("3")]
    public int _3 { get; set; }

    [JsonProperty("4")]
    public int _4 { get; set; }
}

[Serializable]
public class ReplicaReels
{
    public bool enabled { get; set; }
    public int maxReels { get; set; }
    public int minReels { get; set; }
    public string revealMode { get; set; }
    public List<string> availableIn { get; set; }
    public string goldReelSymbol { get; set; }
    public bool evaluateAfterReveal { get; set; }
    public bool randomTriggerPerSpin { get; set; }
}

[Serializable]
public class ReplicaReelsConfig
{
    public bool enabled { get; set; }
    public int maxReels { get; set; }
    public int minReels { get; set; }
    public bool freeGamesOnly { get; set; }
    public GoldReelCount goldReelCount { get; set; }
    public bool revealReplicatedReels { get; set; }
    public bool evaluateWinsAfterReplication { get; set; }
}

[Serializable]
public class WaysConfig
{
    public int rows { get; set; }
    public int ways { get; set; }
    public int reelCount { get; set; }
    public string evaluation { get; set; }
    public int maximumReels { get; set; }
    public int minimumReels { get; set; }
    public bool startFromAnyReel { get; set; }
    public bool consecutiveRequired { get; set; }
    public PaytableIndexByMatch paytableIndexByMatch { get; set; }
}

[Serializable]
public class WildConfig
{
    public bool enabled { get; set; }
    public object symbolId { get; set; }
    public List<object> substitutesFor { get; set; }
    public bool substitutesForScatter { get; set; }
    public bool substitutesForFeatureSymbols { get; set; }
}

// Legacy template bonus classes retained in place for BonusManager compatibility
[Serializable]
public class TreasureHunt
{
    public Wheel wheel { get; set; }
    public bool enabled { get; set; }
    public bool triggered { get; set; }
    public List<string> mapTiles { get; set; }
    public List<int> coinPrizes { get; set; }
    public int initialChances { get; set; }
    public List<int> goldenCoinPrizes { get; set; }
    public List<int> purpleCoinPrizes { get; set; }
    public List<int> speedBoostSteps { get; set; }
    public int bonusSymbolId { get; set; }
    public List<int> requiredReels { get; set; }
    public int minTriggerCount { get; set; }
    public bool disabledDuringFreeGames { get; set; }
}

[Serializable]
public class Wheel
{
    public List<int> coinPrizes { get; set; }
    public List<int> speedBoostSteps { get; set; }
    public List<int> diceThrows { get; set; }
}

[Serializable]
public class Symbol
{
    public int id { get; set; }
    public string name { get; set; }
    public string group { get; set; }
    public List<int> payout { get; set; }
    public int minMatch { get; set; }
    public ReelsInstance reelsInstance { get; set; }
}

#endregion