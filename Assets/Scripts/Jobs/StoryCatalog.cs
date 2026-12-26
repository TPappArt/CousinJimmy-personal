/// <summary>
/// The story: somebody stole Nonna's moonshine recipe, tore it into eight pages and sold one to
/// every boss in town. Later it turns out that there were two more, for the dessert. Before each job somebody says a few words, and the big moments have a
/// comic, see comic.js in the WebGL template.
/// </summary>
public static class StoryCatalog
{
    public const string Jimmy = "Jimmy", Nonna = "Nonna", Tony = "Tony";

    public class Card
    {
        public readonly string Who, Words;

        public Card(string who, string words)
        {
            Who = who;
            Words = words;
        }
    }

    private static readonly Card[] before =
    {
        // The Block
        new Card(Nonna, "Jimmy! My recipe is gone! Eight pages, my whole life! Go ask on 5th Street. Ask loudly."),
        new Card(Tony, "Terrible, cousin. Just terrible. I heard nothing, I was asleep. Try the guys with the fancy cars?"),
        new Card(Jimmy, "One of the car guys talked. Fat Sal is having dinner. I'm not invited, so I'm coming."),
        new Card(Jimmy, "Sal's boys drink at happy hour. Two for one. That goes for me too."),
        new Card(Nonna, "Fat Sal has a page! He runs around when you shoot at him. He is fat, not slow. Hit him again!"),
        // Bar Row
        new Card(Tony, "Page one, wow! You'll never find the others, though. I mean... good luck!"),
        new Card(Jimmy, "Bar Row sells something that smells like Nonna's kitchen. Somebody is cooking from page two."),
        new Card(Nonna, "They water it down, Jimmy. They WATER it DOWN. Go faster."),
        new Card(Jimmy, "Last orders. The Bruno Twins own this street. After tonight they rent."),
        new Card(Nonna, "The twins tore page two in half, because they cannot share. Get both halves."),
        // The Docks
        new Card(Jimmy, "The bottles leave town from the pier. So do people who ask. I'm not asking."),
        new Card(Nonna, "Crates and crates of bad whiskey! Break them all. It is an act of mercy."),
        new Card(Tony, "Careful at the docks. Those guys knew you were coming. No idea how!"),
        new Card(Jimmy, "They turned off the lights. Good. I look better in the dark."),
        new Card(Nonna, "Captain Hook-Nose has page three. He says the sea took it. The sea is a liar too."),
        // Police Row
        new Card(Jimmy, "Somebody told the police about our bar. Only family knows about our bar."),
        new Card(Tony, "They locked up Uncle Gino and his bowling team! Don't shoot the bowling team."),
        new Card(Jimmy, "The station has its own bar now. Grand reopening. I brought a gift."),
        new Card(Nonna, "Page four is in the evidence room. Next to my good pan! Bring the pan."),
        new Card(Jimmy, "Sergeant Crook. With that name, how did he pass the interview?"),
        // The Rail Yard
        new Card(Tony, "The rail yard is empty, cousin. Totally empty. Nobody is hiding behind any crates."),
        new Card(Jimmy, "It was not empty. And now there is gunpowder. Thanks, Tony."),
        new Card(Jimmy, "The night train carries the page. No ticket. I'll explain it to the conductor."),
        new Card(Nonna, "Their bookkeeper wrote down who sold my pages. Get him before he eats the paper!"),
        new Card(Jimmy, "The bookkeeper ate the paper. But Dynamite Dino has page five. It's a bit burnt."),
        // Moretti Mansion
        new Card(Nonna, "Don Moretti sent me flowers. Flowers! After he bought my page six! Wipe your feet anyway."),
        new Card(Jimmy, "His wine cellar is bigger than our street. Was."),
        new Card(Tony, "Someone cut the power up there. Go in through the dark, it's perfectly safe. Bye!"),
        new Card(Jimmy, "The butler always did it. Everybody knows that."),
        new Card(Nonna, "Moretti is quick on his feet, I danced with him in '98. Page six, Jimmy. Finish it."),
        // The Casino
        new Card(Jimmy, "Lucky Louie won page seven at cards. His men are quick. They run when I hit them."),
        new Card(Tony, "The casino? Oh no no. Boring place. Stay home, cousin, have a drink!"),
        new Card(Nonna, "He serves my moonshine in tiny glasses. TINY. Break everything."),
        new Card(Jimmy, "One of the card sharks saw the thief. He is shy, so he will run once. Then we talk."),
        new Card(Jimmy, "Lucky Louie, page seven. Let's see how long luck lasts with holes in it."),
        // Tony's Place
        new Card(Nonna, "My own grandson! Tony! No dessert for him until he is fifty."),
        new Card(Jimmy, "Tony turned off the lights. He owes money to the electric company too."),
        new Card(Nonna, "He opened his own bar with MY recipe and called it Tony's Place. Close it."),
        new Card(Jimmy, "Tony hired the quickest men in town. Of course he did, somebody had to carry the drinks."),
        new Card(Tony, "Cousin! Let's talk about this! We're family! ...No? OK. GET HIM!"),
        // The Big Top
        new Card(Nonna, "Jimmy, sit. There are two more pages. The DESSERT. I said nothing, because you never eat dessert."),
        new Card(Tony, "OK, I sold the dessert too. To the circus. They have shields now. Shoot over them, or through them!"),
        new Card(Jimmy, "The circus moves by plane. I have never shot at a plane before. I'm looking forward to it."),
        new Card(Jimmy, "Bowling night. Uncle Gino's team wants its alley back. They brought snacks."),
        new Card(Nonna, "The Ringmaster has page nine! When he puts on his iron, hit the bullseye. Like at the fair."),
        // Old Money
        new Card(Tony, "Last page, cousin. The museum has it. I mean, had it. I mean, I was never there."),
        new Card(Nonna, "They grow the sugar for MY tiramisu in a glass house. Break the crates, spare the flowers."),
        new Card(Jimmy, "Church on a Sunday. I'll light a candle for each of them."),
        new Card(Jimmy, "Somebody in the bank talks too much. Not to me yet."),
        new Card(Nonna, "The Banker keeps page ten in his vault. Bring it home, Jimmy, and wash your hands. We bake.")
    };

    /// <summary>Who says what before a job.</summary>
    public static Card Before(int job)
    {
        return before[job];
    }

    /// <summary>The comic that belongs to the first time a job is done, or null.</summary>
    public static string ComicAfter(int job)
    {
        switch (job + 1)
        {
            case 5: return "sal";
            case 15: return "docks";
            case 30: return "moretti";
            case 35: return "tony";
            case 40: return "ending";
            default: return null;
        }
    }

    /// <summary>The comic to watch again from a page of the job board, or null.</summary>
    public static string ComicOf(int chapter)
    {
        int last = (chapter + 1) * JobCatalog.JobsPerChapter - 1;
        return last < DataManager.Instance.CurrentGlobalData.LevelIndex ? ComicAfter(last) : null;
    }

    /// <summary>How many there are, as far as Jimmy knows.</summary>
    public static int AllPages
    {
        get { return DataManager.Instance.CurrentGlobalData.LevelIndex < 40 ? 8 : JobCatalog.Chapters.Length; }
    }

    /// <summary>How many pages of the recipe are back: one for every boss.</summary>
    public static int Pages
    {
        get { return System.Math.Min(DataManager.Instance.CurrentGlobalData.LevelIndex, JobCatalog.Count) / JobCatalog.JobsPerChapter; }
    }
}
