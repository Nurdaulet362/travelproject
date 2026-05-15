using System;
using System.Collections.Generic;
using System.Linq;

namespace TravelProject.Models;

public sealed class HomeIndexViewModel
{
    public IReadOnlyList<DestinationViewModel> Destinations { get; init; } = Array.Empty<DestinationViewModel>();
    public bool IsAuthenticated { get; init; }
    public string CurrentUserName { get; init; } = string.Empty;
}

public sealed class DestinationViewModel
{
    public string Slug { get; init; } = string.Empty;
    public string Region { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string CardMeta { get; init; } = string.Empty;
    public string FullDescription { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
    public string CardClass { get; init; } = string.Empty;
    public string Delay { get; init; } = "0s";
    public IReadOnlyList<SocialLinkViewModel> SocialLinks { get; init; } = Array.Empty<SocialLinkViewModel>();
}

public sealed class SocialLinkViewModel
{
    public string Network { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
}

public static class DestinationCatalog
{
    private static readonly IReadOnlyList<DestinationViewModel> Items = new List<DestinationViewModel>
    {
        new()
        {
            Slug = "sharyn-shatqaly",
            Region = "Алматы облысы",
            Title = "Шарын шатқалы",
            Summary = "Табиғаты ерекше, шатқал бойымен серуен және Шарын өзенінің көрінісі.",
            CardMeta = "1 күн | comfort+",
            ImageUrl = "/images/sharyn.jpg",
            CardClass = "card-canyon",
            Delay = "0.05s",
            FullDescription = """
Алматы облысы, Райымбек ауданында орналасқан Шарын шатқалы - Қазақстанның көрікті жерлерінің бірі. Шарын шатқалы табиғатының әсемдігі мен көзтартар ерекше сұлулығымен белгілі.

Шатқал бойымен ағатын Шарын өзені Алатаудан бастау алып, Іле өзеніне құяр жолында Жалаңаш үстіртін кеседі. Өзен ағысы секундына 10-12 шақырымға жетеді. Бұл ағыс рафтинг спортына жарамды.

Табиғаттың мұндай көркі сонау 30 млн жыл бұрын пайда болған. Биіктігі 150-300 м аралығында. Туристердің қызығушылығын оятқан "Долина замков" ұзындығы - 2 км.
""",
            SocialLinks = new List<SocialLinkViewModel>
            {
                new() { Network = "Instagram", Url = "https://www.instagram.com/charyn___official/" }
            }
        },
        new()
        {
            Slug = "kolsay-ozeni",
            Region = "Көлсай өзені",
            Title = "Өзен жағасы және түнгі аспан",
            Summary = "Көктемгі тасқын, балық аулау және тау етегіндегі таза ауа.",
            CardMeta = "2 күн | active",
            ImageUrl = "/images/kolsai.jpg",
            CardClass = "card-lake",
            Delay = "0.1s",
            FullDescription = """
Ұзындығы 40 км, су жиналатын алабы 134 км2. Бастауын Кетпен жотасының баурайынан алып, Іле өзеніне 10 км жетпей жерге сіңіп кетеді.

Көктем айларында суы тасиды. Суы егін шаруашылығына пайдаланылады.
""",
            SocialLinks = new List<SocialLinkViewModel>
            {
                new() { Network = "Instagram", Url = "https://www.instagram.com/kolsay_sayahat/" }
            }
        },
        new()
        {
            Slug = "katon-karagai",
            Region = "Катон-Қарағай",
            Title = "Жасыл Табиғат",
            Summary = "Оңтүстік Алтайдың көркем табиғаты және ЮНЕСКО мұра аймағы.",
            CardMeta = "2 күн | city escape",
            ImageUrl = "/images/katon-karagai.jpg",
            CardClass = "card-city",
            Delay = "0.15s",
            FullDescription = """
Катон-Карагайский государственный национальный парк – это самый большой нацпарк в Казахстане. Его площадь превышает полмиллиона гектаров.

Находится Катон-Карагай в живописнейшем районе Южного Алтая и, находясь в Казахстане, граничит с одной стороны с Россией, а с другой – с Китаем.

В Катон-Карагае обитают около 30 видов животных и птиц, занесенных в Красную книгу. В 2014 году парк вошел в список объектов особо охраняемого наследия ЮНЕСКО.
""",
            SocialLinks = new List<SocialLinkViewModel>
            {
                new() { Network = "Instagram", Url = "https://www.instagram.com/p/DKPCoV5NQad/" }
            }
        },
        new()
        {
            Slug = "mangystau",
            Region = "Маңғыстау",
            Title = "Шөлейт далада экскурсия",
            Summary = "Биік шыңдар, Каспий теңізі және жергілікті тағамдар.",
            CardMeta = "3 күн | explorer",
            ImageUrl = "/images/mangystau.webp",
            CardClass = "card-desert",
            Delay = "0.2s",
            FullDescription = """
Маңғыстау бағыты шөлейт ландшафт пен Каспий жағалауын біріктіреді.

Маршрутқа табиғи шоқылар, көркем панорамалар және жергілікті тағам дәмін көру кіреді.
""",
            SocialLinks = new List<SocialLinkViewModel>
            {
                new() { Network = "Instagram", Url = "https://www.instagram.com/explore/tags/mangystau/" },
                new() { Network = "TikTok", Url = "https://www.tiktok.com/tag/mangystau" }
            }
        },
        new()
        {
            Slug = "burabay",
            Region = "Ақмола облысы",
            Title = "Бурабай",
            Summary = "Қарағайлы орман, Жұмбақтас маңы және көл жағасындағы тынық күндер.",
            CardMeta = "4 күн | relaxed",
            ImageUrl = "/images/burabay.jpg",
            CardClass = "card-rail",
            Delay = "0.25s",
            FullDescription = """
Бурабай маршруты табиғат пен тыныш демалысты ұнататын қонақтарға арналған.

Көл маңы серуені, қарағайлы орман және фото-тоқтау нүктелері бар толық бағдарлама ұсынылады.
""",
            SocialLinks = new List<SocialLinkViewModel>
            {
                new() { Network = "Instagram", Url = "https://www.instagram.com/explore/tags/burabay/" },
                new() { Network = "TikTok", Url = "https://www.tiktok.com/tag/burabay" }
            }
        },
        new()
        {
            Slug = "turkistan",
            Region = "Түркістан",
            Title = "Ясауи ізімен рухани сапар",
            Summary = "Көне сәулет, ұлттық тағам және тарихи мекендер.",
            CardMeta = "Икемді | private",
            ImageUrl = "/images/turkistan.webp",
            CardClass = "card-custom",
            Delay = "0.3s",
            FullDescription = """
Түркістан бағыты тарихи және рухани орындарға басымдық береді.

Қожа Ахмет Ясауи кесенесі маңы, көне сәулет ескерткіштері және ұлттық ас мәзірімен танысу қарастырылған.
""",
            SocialLinks = new List<SocialLinkViewModel>
            {
                new() { Network = "Instagram", Url = "https://www.instagram.com/explore/tags/turkistan/" },
                new() { Network = "TikTok", Url = "https://www.tiktok.com/tag/turkistan" }
            }
        }
    };

    public static IReadOnlyList<DestinationViewModel> GetAll() => Items;

    public static DestinationViewModel? FindBySlug(string slug)
    {
        return Items.FirstOrDefault(item =>
            string.Equals(item.Slug, slug, StringComparison.OrdinalIgnoreCase));
    }
}
