using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;

namespace ThaiLearning.Client.Pages
{
    public sealed partial class CulturePage : Page
    {
        private List<CultureTopic> _topics;

        public CulturePage()
        {
            this.InitializeComponent();
            _topics = GetCultureTopics();
            CultureList.ItemsSource = _topics;
        }

        private void CultureList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count == 0) { DetailBorder.Visibility = Visibility.Collapsed; return; }
            if (e.AddedItems[0] is CultureTopic topic)
            {
                DetailIcon.Text = topic.Icon;
                DetailTitle.Text = topic.Title;
                DetailSubtitle.Text = topic.Subtitle;
                DetailContent.Text = topic.Content;
                DetailKeywords.Text = topic.Keywords;
                DetailBorder.Visibility = Visibility.Visible;
            }
        }

        private static List<CultureTopic> GetCultureTopics() => new()
        {
            new CultureTopic
            {
                Icon = "🙏", Title = "The Wai (ไหว้)", Subtitle = "Traditional Thai Greeting",
                Content = "The wai is the traditional Thai greeting, performed by pressing your palms together in a prayer-like gesture and bowing your head slightly. The height of your hands indicates the level of respect:\n\n" +
                "• Chest level — for greeting peers and equals\n" +
                "• Nose level — for greeting elders, parents, and teachers\n" +
                "• Forehead level — for greeting monks and royalty\n\n" +
                "The wai is also used to say thank you, apologize, and show respect. Younger people or those of lower social status are expected to initiate the wai. A monk never returns a wai from a layperson — they may acknowledge it with a nod instead.\n\n" +
                "When greeting someone with a wai, you can say สวัสดี (sà-wàt-dii) along with the polite particle ครับ (male) or ค่ะ (female). In casual situations among close friends, a simple head nod may replace the full wai.\n\n" +
                "The depth of your bow also matters — a deeper bow shows more respect. When receiving a wai from someone younger or of lower status, you should return it but with hands at a lower position.",
                Keywords = "ไหว้ (wâi) = to wai/bow | สวัสดี (sà-wàt-dii) = hello | ครับ (khráp) = polite particle (male) | ค่ะ (khâ) = polite particle (female) | แสดงความเคารพ (sà-dɛɛng khwaam khao-róp) = to show respect"
            },
            new CultureTopic
            {
                Icon = "☸️", Title = "Buddhism (พระพุทธศาสนา)", Subtitle = "The Heart of Thai Culture",
                Content = "Over 95% of Thai people practice Theravada Buddhism, which profoundly shapes daily life, language, and social interactions.\n\n" +
                "Temples (วัด - wát) are found in every community and serve as centers for religious ceremonies, education, and community gatherings. Thailand has over 40,000 temples. The most famous include Wat Phra Kaew (Temple of the Emerald Buddha) in Bangkok and Wat Phra That Doi Suthep in Chiang Mai.\n\n" +
                "Thai men are traditionally expected to ordain as monks (บวช - bùat) for at least a short period, usually during the rainy season retreat (พรรษา - phan-sǎa). This is considered a way to make merit for one's parents.\n\n" +
                "Daily practices include:\n• ตักบาตร (tàk-bàat) — Offering food to monks during their morning alms round\n• ทำบุญ (tham-bun) — Making merit through donations, volunteering, or temple visits\n• สวดมนต์ (sùat-mon) — Chanting prayers\n• กราบพระ (kràap-phrá) — Prostrating before Buddha images\n\n" +
                "Key Buddhist concepts like กรรม (kam - karma), บุญ (bun - merit), and ธรรม (tham - dharma) deeply influence daily conversation. 'ทำบุญ' (make merit) is one of the most common phrases in Thai culture.",
                Keywords = "วัด (wát) = temple | พระ (phrá) = monk | บวช (bùat) = to ordain | ทำบุญ (tham-bun) = make merit | ตักบาตร (tàk-bàat) = give alms | กรรม (kam) = karma | บุญ (bun) = merit | ธรรม (tham) = dharma | สวดมนต์ (sùat-mon) = chant prayers"
            },
            new CultureTopic
            {
                Icon = "👑", Title = "The Monarchy (สถาบันพระมหากษัตริย์)", Subtitle = "Reverence and Royal Language",
                Content = "The Thai monarchy is deeply revered. The current Chakri dynasty has reigned since 1782, and the monarchy is one of the three pillars of Thai identity alongside nation and religion.\n\n" +
                "Thailand has a special Royal language (ราชาศัพท์ - raa-chaa-sàp) used when speaking about or to the King and royal family. This is an entirely different vocabulary:\n\n" +
                "Common → Royal:\n• กิน (eat) → เสวย (sà-wǒei)\n• นอน (sleep) → บรรทม (ban-thom)\n• ไป (go) → เสด็จ (sà-dèt)\n• พูด (speak) → ตรัส (tràt)\n• ตาย (die) → สวรรคต (sà-wǎn-ná-khót)\n\n" +
                "Cultural practices include:\n• Standing during the royal anthem (played before movies and at 8 AM/6 PM daily in public spaces)\n• Showing respect for images of the King (never stepping on currency, as it bears the King's image)\n• Observing royal ceremonies and national holidays\n\n" +
                "Lèse-majesté laws protect the dignity of the monarchy. Speaking disrespectfully about the royal family is a criminal offense in Thailand.",
                Keywords = "ราชาศัพท์ (raa-chaa-sàp) = royal language | พระมหากษัตริย์ (phrá-má-hǎa-kà-sàt) = king | เสวย (sà-wǒei) = to eat (royal) | เสด็จ (sà-dèt) = to go (royal) | ตรัส (tràt) = to speak (royal)"
            },
            new CultureTopic
            {
                Icon = "🎉", Title = "Festivals (เทศกาล)", Subtitle = "Celebrations Throughout the Year",
                Content = "Thailand celebrates numerous festivals throughout the year, blending Buddhist, Brahmin, and animist traditions:\n\n" +
                "🌊 สงกรานต์ (Songkran) — April 13-15\nThai New Year celebrated with water splashing, temple visits, and respect for elders. Traditionally, scented water is gently poured on elders' hands (รดน้ำดำหัว) to ask for blessings. The modern celebration features massive water fights on the streets. Songkran was added to UNESCO's list of Intangible Cultural Heritage in 2023.\n\n" +
                "🏮 ลอยกระทง (Loy Krathong) — Full moon of November\nPeople float decorated baskets (กระทง) made from banana leaves, flowers, candles, and incense on waterways. It honors the water goddess Phra Mae Khongkha and symbolizes releasing negativity. In Chiang Mai, the accompanying Yi Peng festival features thousands of sky lanterns.\n\n" +
                "🕯️ วิสาขบูชา (Visakha Bucha) — Full moon of May\nCelebrates Buddha's birth, enlightenment, and death (parinibbana). Devotees perform เวียนเทียน (wien-thian) — a candlelit procession circling the temple three times.\n\n" +
                "🙏 มาฆบูชา (Makha Bucha) — Full moon of February\nCommemorates the day 1,250 disciples spontaneously gathered to hear Buddha's sermon. Also observed with candlelit temple processions.\n\n" +
                "🌾 เข้าพรรษา (Khao Phansa) — July\nThe beginning of Buddhist Lent, a three-month period when monks stay at their temples. Many Thai men choose to ordain during this period.",
                Keywords = "สงกรานต์ (sǒng-kraan) = Songkran | ลอยกระทง (lɔɔi-krà-thong) = Loy Krathong | วิสาขบูชา (wí-sǎa-khá-buu-chaa) = Visakha Bucha | เวียนเทียน (wian-thian) = candlelit procession | กระทง (krà-thong) = floating basket | เข้าพรรษา (khâo-phan-sǎa) = Buddhist Lent"
            },
            new CultureTopic
            {
                Icon = "🍜", Title = "Food Culture (วัฒนธรรมอาหาร)", Subtitle = "The Social Heart of Thailand",
                Content = "Food is central to Thai social life. The common greeting กินข้าวหรือยัง (kin khâaw rǔue yang — 'Have you eaten rice yet?') reveals how important meals are in Thai society.\n\n" +
                "Thai cuisine masterfully balances five fundamental flavors:\n• หวาน (wǎan) — sweet\n• เปรี้ยว (bprîaw) — sour\n• เค็ม (khem) — salty\n• เผ็ด (phèt) — spicy\n• ขม (khǒm) — bitter\n\n" +
                "Dining etiquette:\n• Meals are shared communally with dishes placed in the center\n• Thais eat with a spoon in the right hand and a fork in the left (chopsticks only for noodle soups)\n• The eldest person or host orders and is served first\n• It is polite to take small portions and go back for more\n\n" +
                "Iconic Thai dishes:\n• ส้มตำ (sôm-tam) — Green papaya salad, originally from Isaan (northeast Thailand)\n• ผัดไทย (phàt-thai) — Stir-fried rice noodles with shrimp, tofu, and peanuts\n• ต้มยำกุ้ง (tôm-yam-kûng) — Hot and sour shrimp soup\n• แกงเขียวหวาน (kɛɛng-khǐaw-wǎan) — Green curry with coconut milk\n• ข้าวมันไก่ (khâaw-man-kài) — Hainanese chicken rice\n\n" +
                "Street food culture is vibrant and affordable. Bangkok was named the world's best street food city by CNN Travel. Vendors serve complete meals for 40-80 baht ($1-2 USD).",
                Keywords = "กินข้าว (kin-khâaw) = eat rice/eat a meal | อร่อย (à-ràwy) = delicious | เผ็ด (phèt) = spicy | ส้มตำ (sôm-tam) = papaya salad | ผัดไทย (phàt-thai) = pad thai | ต้มยำ (tôm-yam) = hot-sour soup | แกง (kɛɛng) = curry | ข้าวเหนียว (khâaw-nǐaw) = sticky rice"
            },
            new CultureTopic
            {
                Icon = "🤝", Title = "Social Etiquette (มารยาท)", Subtitle = "Harmony, Face, and Respect",
                Content = "Thai culture places enormous value on social harmony, respect, and maintaining หน้า (nâa — face/reputation).\n\n" +
                "The Head and Feet:\n• The head is considered the highest and most sacred part of the body — never touch anyone's head, even a child's\n• Feet are the lowest and most unclean — never point your feet at people, Buddha images, or temples\n• Shoes are always removed before entering homes and temples\n• Never step over someone who is sitting or lying down\n\n" +
                "Emotional Control:\n• ใจเย็น (jai-yen — cool heart) is highly valued. Losing your temper publicly is considered very shameful\n• The concept of สบาย (sà-baai — comfortable/relaxed) permeates daily life\n• ไม่เป็นไร (mâi-bpen-rai — 'never mind/no worries') captures the Thai approach to small problems\n• Smiling is extremely important — Thailand is called 'The Land of Smiles' (สยามเมืองยิ้ม)\n\n" +
                "Social Hierarchy:\n• Age determines seniority — the พี่-น้อง (older-younger) system governs most social interactions\n• Teachers (ครู/อาจารย์) receive enormous respect — วันไหว้ครู (Teacher Appreciation Day) is widely celebrated\n• Avoid pointing at people with a finger — use an open palm gesture instead\n• When passing between people or in front of someone seated, lower your body slightly as a sign of respect",
                Keywords = "หน้า (nâa) = face/reputation | ใจเย็น (jai-yen) = cool-hearted/calm | สบาย (sà-baai) = comfortable | ไม่เป็นไร (mâi-bpen-rai) = never mind | พี่ (phîi) = older person | น้อง (nɔ́ɔng) = younger person | ครู (khruu) = teacher | มารยาท (maa-rá-yâat) = etiquette"
            },
            new CultureTopic
            {
                Icon = "🗣️", Title = "Language Registers (ระดับภาษา)", Subtitle = "Formal, Informal, and Royal",
                Content = "Thai has distinct registers of speech that vary by formality, social context, and who you're addressing.\n\n" +
                "Informal/Casual Thai:\n• ผม/ฉัน (phǒm/chǎn) for 'I'\n• กิน (kin) for 'eat'\n• ไป (bpai) for 'go'\n• Used with friends, family, and peers\n\n" +
                "Formal Thai:\n• ดิฉัน (dì-chǎn) for 'I' (female, formal)\n• กระผม (krà-phǒm) for 'I' (male, very formal)\n• รับประทาน (ráp-prà-thaan) for 'eat'\n• Used in speeches, news, official settings\n\n" +
                "Royal Language (ราชาศัพท์):\n• Completely different vocabulary set\n• เสวย (sà-wǒei) for 'eat', เสด็จ (sà-dèt) for 'go'\n• Used exclusively when referring to royalty\n\n" +
                "Pronouns change based on relationship:\n• พี่ (phîi) — older sibling/person\n• น้อง (nɔ́ɔng) — younger sibling/person\n• ลุง (lung) — uncle/older man\n• ป้า (bpâa) — aunt/older woman\n• หนู (nǔu) — young person (lit. 'mouse')\n\n" +
                "Polite particles ครับ (khráp, male) and ค่ะ/คะ (khâ/khá, female) are essential. Dropping them in formal situations is considered rude. The question form uses คะ (rising tone) while statements use ค่ะ (falling tone).",
                Keywords = "ครับ (khráp) = polite particle (male) | ค่ะ (khâ) = polite particle (female, statement) | คะ (khá) = polite particle (female, question) | ราชาศัพท์ (raa-chaa-sàp) = royal vocabulary | ดิฉัน (dì-chǎn) = I (female, formal) | กระผม (krà-phǒm) = I (male, formal)"
            },
            new CultureTopic
            {
                Icon = "🎭", Title = "Thai Arts (ศิลปะไทย)", Subtitle = "Traditional Performing and Visual Arts",
                Content = "Thailand has a rich artistic heritage spanning centuries:\n\n" +
                "🩰 Classical Dance (นาฏศิลป์):\nThai classical dance (khon and lakhon) features elaborate costumes, slow graceful movements, and stories from the Ramakien (Thai version of the Indian Ramayana). Dancers train from childhood, learning specific hand positions (ท่ารำ) that convey meaning. Khon performances feature ornate masks and are traditionally performed only for royalty.\n\n" +
                "🥊 Muay Thai (มวยไทย):\nThe 'Art of Eight Limbs' uses fists, elbows, knees, and shins. It originated as battlefield combat and evolved into Thailand's national sport. The pre-fight Wai Kru Ram Muay dance pays respect to teachers. Muay Thai was recognized by UNESCO in 2023.\n\n" +
                "🎵 Traditional Music:\nThai music uses a pentatonic scale and unique instruments like the ระนาด (ranat — xylophone), ซอ (saw — fiddle), and ขิม (khim — hammered dulcimer). The classical ensemble is called วงปี่พาทย์ (wong-pii-phâat).\n\n" +
                "🏛️ Temple Architecture:\nThai temple architecture features distinctive multi-tiered roofs with chofa (sky tassels) finials, elaborate gold leaf decoration, and guardian figures (ยักษ์ - yák). The styles evolved through Sukhothai, Ayutthaya, and Rattanakosin periods.",
                Keywords = "นาฏศิลป์ (nâat-tà-sǐn) = classical dance | มวยไทย (muai-thai) = Thai boxing | ระนาด (rá-nâat) = xylophone | วงปี่พาทย์ (wong-pìi-phâat) = classical ensemble | โขน (khǒon) = masked drama | ท่ารำ (thâa-ram) = dance pose"
            },
            new CultureTopic
            {
                Icon = "🏠", Title = "Thai House & Living (บ้านไทย)", Subtitle = "Traditional Architecture and Home Life",
                Content = "Traditional Thai houses (เรือนไทย — rʉan-thai) are elevated wooden structures designed for the tropical climate:\n\n" +
                "Architecture features:\n• Built on stilts to protect from flooding and provide shade/storage below\n• Steep, multi-gabled roofs for rapid rainwater drainage\n• Open-plan interiors with natural ventilation\n• Separate structures connected by covered walkways\n• A spirit house (ศาลพระภูมิ — sǎan-phrá-phuum) is placed in the compound\n\n" +
                "Home etiquette:\n• Always remove shoes before entering (ถอดรองเท้า — thɔ̀ɔt-rɔɔng-tháaw)\n• The threshold (ธรณีประตู — thɔɔ-rá-nii-bprà-tuu) is sacred — never step on it\n• Greet the homeowner with a wai when visiting\n• Bring a small gift (fruit, sweets, or flowers)\n• Sit on the floor with legs tucked to one side — never point feet at the house shrine\n\n" +
                "Modern Thai homes often blend traditional and contemporary styles. Urban apartments are common, but many families maintain small spirit houses outside. The kitchen is traditionally separate from the main house due to cooking smoke and fire risk.",
                Keywords = "เรือนไทย (rʉan-thai) = Thai house | ศาลพระภูมิ (sǎan-phrá-phuum) = spirit house | ถอดรองเท้า (thɔ̀ɔt-rɔɔng-tháaw) = remove shoes | ธรณีประตู (thɔɔ-rá-nii-bprà-tuu) = threshold | บ้าน (bâan) = house/home"
            }
        };
    }

    public class CultureTopic
    {
        public string Icon { get; set; } = "";
        public string Title { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public string Content { get; set; } = "";
        public string Keywords { get; set; } = "";
    }
}
