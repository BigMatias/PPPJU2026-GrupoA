using System.Collections.Generic;

public class GauchoContext
{
    public ScoreManager scoreMng;
    public Card playedCard;
    public IReadOnlyList<Card> hand;
    public bool wonLastRound;
}
