-- =============================================
-- ThaiLearning Database - Seed Data Script
-- Run this against ThaiLearningDB.mdf via LocalDB
-- =============================================

-- === 44 THAI CONSONANTS ===
SET IDENTITY_INSERT Consonants ON;
INSERT INTO Consonants (Id, Symbol, Name, Class, Sound, IPA, Meaning) VALUES
(1,  N'ก', N'กอ ไก่', N'Mid', N'k', N'k', N'Chicken'),
(2,  N'ข', N'ขอ ไข่', N'High', N'kh', N'kʰ', N'Egg'),
(3,  N'ฃ', N'ขอ ขวด', N'High', N'kh', N'kʰ', N'Bottle (obsolete)'),
(4,  N'ค', N'คอ ควาย', N'Low', N'kh', N'kʰ', N'Buffalo'),
(5,  N'ฅ', N'คอ คน', N'Low', N'kh', N'kʰ', N'Person (obsolete)'),
(6,  N'ฆ', N'ฆอ ระฆัง', N'Low', N'kh', N'kʰ', N'Bell'),
(7,  N'ง', N'งอ งู', N'Low', N'ng', N'ŋ', N'Snake'),
(8,  N'จ', N'จอ จาน', N'Mid', N'j', N'tɕ', N'Plate'),
(9,  N'ฉ', N'ฉอ ฉิ่ง', N'High', N'ch', N'tɕʰ', N'Cymbals'),
(10, N'ช', N'ชอ ช้าง', N'Low', N'ch', N'tɕʰ', N'Elephant'),
(11, N'ซ', N'ซอ โซ่', N'Low', N's', N's', N'Chain'),
(12, N'ฌ', N'ฌอ เฌอ', N'Low', N'ch', N'tɕʰ', N'Tree'),
(13, N'ญ', N'ญอ หญิง', N'Low', N'y', N'j', N'Woman'),
(14, N'ฎ', N'ฎอ ชฎา', N'Mid', N'd', N'd', N'Crown'),
(15, N'ฏ', N'ฏอ ปฏัก', N'Mid', N't', N't', N'Spear'),
(16, N'ฐ', N'ฐอ ฐาน', N'High', N'th', N'tʰ', N'Base'),
(17, N'ฑ', N'ฑอ มณโฑ', N'Low', N'th', N'tʰ', N'Montho'),
(18, N'ฒ', N'ฒอ ผู้เฒ่า', N'Low', N'th', N'tʰ', N'Elder'),
(19, N'ณ', N'ณอ เณร', N'Low', N'n', N'n', N'Novice monk'),
(20, N'ด', N'ดอ เด็ก', N'Mid', N'd', N'd', N'Child'),
(21, N'ต', N'ตอ เต่า', N'Mid', N't', N't', N'Turtle'),
(22, N'ถ', N'ถอ ถุง', N'High', N'th', N'tʰ', N'Bag'),
(23, N'ท', N'ทอ ทหาร', N'Low', N'th', N'tʰ', N'Soldier'),
(24, N'ธ', N'ธอ ธง', N'Low', N'th', N'tʰ', N'Flag'),
(25, N'น', N'นอ หนู', N'Low', N'n', N'n', N'Mouse'),
(26, N'บ', N'บอ ใบไม้', N'Mid', N'b', N'b', N'Leaf'),
(27, N'ป', N'ปอ ปลา', N'Mid', N'p', N'p', N'Fish'),
(28, N'ผ', N'ผอ ผึ้ง', N'High', N'ph', N'pʰ', N'Bee'),
(29, N'ฝ', N'ฝอ ฝา', N'High', N'f', N'f', N'Lid'),
(30, N'พ', N'พอ พาน', N'Low', N'ph', N'pʰ', N'Tray'),
(31, N'ฟ', N'ฟอ ฟัน', N'Low', N'f', N'f', N'Teeth'),
(32, N'ภ', N'ภอ สำเภา', N'Low', N'ph', N'pʰ', N'Junk/Ship'),
(33, N'ม', N'มอ ม้า', N'Low', N'm', N'm', N'Horse'),
(34, N'ย', N'ยอ ยักษ์', N'Low', N'y', N'j', N'Giant'),
(35, N'ร', N'รอ เรือ', N'Low', N'r', N'r', N'Boat'),
(36, N'ล', N'ลอ ลิง', N'Low', N'l', N'l', N'Monkey'),
(37, N'ว', N'วอ แหวน', N'Low', N'w', N'w', N'Ring'),
(38, N'ศ', N'ศอ ศาลา', N'High', N's', N's', N'Pavilion'),
(39, N'ษ', N'ษอ ฤๅษี', N'High', N's', N's', N'Hermit'),
(40, N'ส', N'สอ เสือ', N'High', N's', N's', N'Tiger'),
(41, N'ห', N'หอ หีบ', N'High', N'h', N'h', N'Chest/Box'),
(42, N'ฬ', N'ฬอ จุฬา', N'Low', N'l', N'l', N'Kite'),
(43, N'อ', N'ออ อ่าง', N'Mid', N'(silent)', N'ʔ', N'Basin'),
(44, N'ฮ', N'ฮอ นกฮูก', N'Low', N'h', N'h', N'Owl');
SET IDENTITY_INSERT Consonants OFF;

-- === 27 VOWELS & DIPHTHONGS ===
SET IDENTITY_INSERT Vowels ON;
INSERT INTO Vowels (Id, Symbol, Name, Type, Length, IPA) VALUES
(1,  N'-ะ',   N'Sara A',       N'Simple', N'Short', N'a'),
(2,  N'-า',   N'Sara Aa',      N'Simple', N'Long',  N'aː'),
(3,  N'-ิ',   N'Sara I',       N'Simple', N'Short', N'i'),
(4,  N'-ี',   N'Sara Ii',      N'Simple', N'Long',  N'iː'),
(5,  N'-ึ',   N'Sara Ue',      N'Simple', N'Short', N'ɯ'),
(6,  N'-ื',   N'Sara Uee',     N'Simple', N'Long',  N'ɯː'),
(7,  N'-ุ',   N'Sara U',       N'Simple', N'Short', N'u'),
(8,  N'-ู',   N'Sara Uu',      N'Simple', N'Long',  N'uː'),
(9,  N'เ-ะ',  N'Sara E',       N'Simple', N'Short', N'e'),
(10, N'เ-',   N'Sara Ee',      N'Simple', N'Long',  N'eː'),
(11, N'แ-ะ',  N'Sara Ae',      N'Simple', N'Short', N'ɛ'),
(12, N'แ-',   N'Sara Aee',     N'Simple', N'Long',  N'ɛː'),
(13, N'โ-ะ',  N'Sara O',       N'Simple', N'Short', N'o'),
(14, N'โ-',   N'Sara Oo',      N'Simple', N'Long',  N'oː'),
(15, N'เ-าะ', N'Sara Aw',      N'Simple', N'Short', N'ɔ'),
(16, N'-อ',   N'Sara Aw (long)', N'Simple', N'Long', N'ɔː'),
(17, N'เ-อะ', N'Sara Oe',      N'Simple', N'Short', N'ɤ'),
(18, N'เ-อ',  N'Sara Oee',     N'Simple', N'Long',  N'ɤː'),
(19, N'เ-ีย', N'Sara Ia',      N'Diphthong', N'Long', N'iːa'),
(20, N'เ-ือ', N'Sara Uea',     N'Diphthong', N'Long', N'ɯːa'),
(21, N'-ัว',  N'Sara Ua',      N'Diphthong', N'Long', N'uːa'),
(22, N'ไ-',   N'Sara Ai Mai Malai', N'Diphthong', N'Short', N'aj'),
(23, N'ใ-',   N'Sara Ai Mai Muan',  N'Diphthong', N'Short', N'aj'),
(24, N'เ-า',  N'Sara Ao',      N'Diphthong', N'Short', N'aw'),
(25, N'-ำ',   N'Sara Am',      N'Special', N'Short', N'am'),
(26, N'ฤ',    N'Rue',          N'Special', N'Short', N'rɯ'),
(27, N'ฤๅ',   N'Rue (long)',   N'Special', N'Long',  N'rɯː');
SET IDENTITY_INSERT Vowels OFF;

-- === 4 TONE MARKS ===
SET IDENTITY_INSERT ToneMarks ON;
INSERT INTO ToneMarks (Id, Symbol, Name, ToneName) VALUES
(1, N'◌่', N'Mai Ek',      N'Low Tone'),
(2, N'◌้', N'Mai Tho',     N'Falling Tone'),
(3, N'◌๊', N'Mai Tri',     N'High Tone'),
(4, N'◌๋', N'Mai Chattawa', N'Rising Tone');
SET IDENTITY_INSERT ToneMarks OFF;

-- === 14 TONE RULES ===
SET IDENTITY_INSERT ToneRules ON;
INSERT INTO ToneRules (Id, ConsonantClass, ToneMark, LiveSyllable, ResultingTone, Example) VALUES
(1,  N'Mid',  NULL,      1, N'Mid Tone',     N'กา (kaa) - crow'),
(2,  N'Mid',  NULL,      0, N'Low Tone',     N'กก (kòk) - to hug'),
(3,  N'Mid',  N'◌่',     1, N'Low Tone',     N'ก่า (kàa)'),
(4,  N'Mid',  N'◌้',     1, N'Falling Tone', N'ก้า (kâa)'),
(5,  N'Mid',  N'◌๊',     1, N'High Tone',    N'ก๊า (káa)'),
(6,  N'Mid',  N'◌๋',     1, N'Rising Tone',  N'ก๋า (kǎa)'),
(7,  N'High', NULL,      1, N'Rising Tone',  N'ขา (khǎa) - leg'),
(8,  N'High', NULL,      0, N'Low Tone',     N'ขก (khòk)'),
(9,  N'High', N'◌่',     1, N'Low Tone',     N'ข่า (khàa) - galangal'),
(10, N'High', N'◌้',     1, N'Falling Tone', N'ข้า (khâa) - slave'),
(11, N'Low',  NULL,      1, N'Mid Tone',     N'คา (khaa) - to stick'),
(12, N'Low',  NULL,      0, N'High Tone',    N'คก (khók)'),
(13, N'Low',  N'◌่',     1, N'Falling Tone', N'ค่า (khâa) - value'),
(14, N'Low',  N'◌้',     1, N'High Tone',    N'ค้า (kháa) - to trade');
SET IDENTITY_INSERT ToneRules OFF;

-- === 15 GRAMMAR PATTERNS (A1-B2) ===
SET IDENTITY_INSERT GrammarPatterns ON;
INSERT INTO GrammarPatterns (Id, Title, Structure, Description, Level, Category, ExampleThai, ExampleTrans, ExampleIPA) VALUES
(1, N'Basic SVO Word Order', N'Subject + Verb + Object', N'Thai follows Subject-Verb-Object order like English. Unlike English, there is no verb conjugation for tense or person.', N'A1', N'Word Order', N'ฉันกินข้าว', N'I eat rice.', N'tɕʰǎn kin kʰâːw'),
(2, N'Negation with ไม่', N'Subject + ไม่ (mâi) + Verb', N'Place ไม่ before the verb to negate it. This is the most common negator.', N'A1', N'Particles', N'เขาไม่ชอบ', N'He does not like.', N'kʰǎw mâj tɕʰɔ̂ːp'),
(3, N'Yes/No Questions with ไหม', N'Statement + ไหม (mǎi)?', N'Add ไหม at the end of a statement to form a yes/no question.', N'A1', N'Particles', N'คุณชอบไหม', N'Do you like it?', N'kʰun tɕʰɔ̂ːp mǎj'),
(4, N'Classifiers (Counting)', N'Number + Classifier (+ Noun)', N'Thai uses classifiers when counting. Each noun category has a specific classifier.', N'A1', N'Classifiers', N'แมวสองตัว', N'Two cats', N'mɛːw sɔ̌ːŋ tuːa'),
(5, N'Adjective Placement', N'Noun + Adjective', N'Adjectives come AFTER the noun in Thai, the opposite of English.', N'A1', N'Word Order', N'บ้านใหญ่', N'Big house', N'bâːn jàj'),
(6, N'Polite Particles ครับ/ค่ะ', N'Statement + ครับ (male) / ค่ะ (female)', N'Add ครับ or ค่ะ at the end of sentences for politeness.', N'A1', N'Particles', N'ขอบคุณครับ', N'Thank you (male).', N'kʰɔ̀ːp kʰun kʰráp'),
(7, N'Past Tense with แล้ว', N'Subject + Verb + แล้ว', N'Add แล้ว after the verb to indicate past tense.', N'A2', N'Modifiers', N'ฉันกินแล้ว', N'I already ate.', N'tɕʰǎn kin lɛ́ːw'),
(8, N'Continuous Action with กำลัง', N'Subject + กำลัง + Verb', N'Place กำลัง before the verb for ongoing actions.', N'A2', N'Modifiers', N'เขากำลังทำงาน', N'He is working.', N'kʰǎw kam.laŋ tʰam ŋaːn'),
(9, N'Comparisons with กว่า', N'A + Adjective + กว่า + B', N'กว่า after adjective for comparatives.', N'A2', N'Modifiers', N'เขาสูงกว่าฉัน', N'He is taller than me.', N'kʰǎw sǔːŋ kwàː tɕʰǎn'),
(10, N'Possessives with ของ', N'Noun + ของ + Owner', N'ของ indicates possession.', N'A2', N'Word Order', N'หนังสือของฉัน', N'My book', N'nǎŋ.sɯ̌ː kʰɔ̌ːŋ tɕʰǎn'),
(11, N'Conditional with ถ้า...ก็', N'ถ้า + Condition + ก็ + Result', N'ถ้า introduces condition, ก็ introduces result.', N'B1', N'Word Order', N'ถ้าฝนตกก็จะไม่ไป', N'If it rains, I won''t go.', N'tʰâː fǒn tòk kɔ̂ː tɕàʔ mâj paj'),
(12, N'Passive Voice with ถูก', N'Subject + ถูก + Verb', N'ถูก marks passive voice, often implies negativity.', N'B1', N'Word Order', N'เขาถูกตี', N'He was hit.', N'kʰǎw tʰùːk tiː'),
(13, N'Relative Clauses with ที่', N'Noun + ที่ + Clause', N'ที่ functions as relative pronoun (who/which/that).', N'B1', N'Modifiers', N'คนที่ยืนอยู่ตรงนั้น', N'The person standing there.', N'kʰon tʰîː jɯːn jùː troŋ nán'),
(14, N'Resultative Compounds', N'Verb1 + Verb2 (result)', N'Two verbs combined where second shows result of first.', N'B2', N'Word Order', N'กินหมด', N'Eat up (eat until finished)', N'kin mòt'),
(15, N'Topic-Comment Structure', N'Topic + Comment', N'Topic stated first, followed by a comment about it.', N'B2', N'Word Order', N'ภาษาไทยเรียนยาก', N'Thai is hard to learn.', N'pʰaː.sǎː tʰaj riːan jâːk');
SET IDENTITY_INSERT GrammarPatterns OFF;

-- === 8 COURSES (Beginner & Intermediate) ===
SET IDENTITY_INSERT Courses ON;
INSERT INTO Courses (Id, Title, Level, Topic, ThaiText, EnglishText, Vocabulary) VALUES
(1, N'Hello and Goodbye', N'Beginner', N'Greetings',
   N'สวัสดีครับ ผมชื่อสมชาย ยินดีที่ได้รู้จักครับ คุณชื่ออะไรครับ สบายดีไหมครับ ขอบคุณครับ แล้วเจอกันครับ',
   N'Hello! My name is Somchai. Nice to meet you. What is your name? How are you? Thank you. See you later.',
   N'สวัสดี = Hello | ชื่อ = Name | ยินดี = Glad | รู้จัก = To know | สบายดี = Fine | ขอบคุณ = Thank you'),
(2, N'At the Market', N'Beginner', N'Food',
   N'ผมไปตลาด ผมซื้อผลไม้ มะม่วงอร่อยมาก ส้มราคาเท่าไหร่ครับ ขอมะม่วงสองกิโลครับ แพงไปไหม ลดได้ไหมครับ',
   N'I go to the market. I buy fruit. The mango is delicious. How much are oranges? Two kilos of mango please. Too expensive? Can you lower the price?',
   N'ตลาด = Market | ซื้อ = Buy | ผลไม้ = Fruit | มะม่วง = Mango | อร่อย = Delicious | ราคา = Price | แพง = Expensive'),
(3, N'Taking a Taxi', N'Beginner', N'Travel',
   N'ผมต้องการไปสนามบิน ไปเท่าไหร่ครับ ไกลไหมครับ ใช้เวลานานเท่าไหร่ เลี้ยวซ้ายครับ ตรงไปครับ จอดตรงนี้ครับ',
   N'I want to go to the airport. How much? Is it far? How long? Turn left. Go straight. Stop here.',
   N'สนามบิน = Airport | ไกล = Far | เวลา = Time | เลี้ยวซ้าย = Turn left | ตรงไป = Go straight | จอด = Stop'),
(4, N'My Family', N'Beginner', N'Family',
   N'ครอบครัวของผมมีห้าคน พ่อ แม่ พี่สาว ผม และน้องชาย พ่อเป็นหมอ แม่เป็นครู พี่สาวเรียนมหาวิทยาลัย',
   N'My family has five people: father, mother, older sister, me, and younger brother. Father is a doctor. Mother is a teacher. Older sister studies at university.',
   N'ครอบครัว = Family | พ่อ = Father | แม่ = Mother | พี่สาว = Older sister | น้องชาย = Younger brother | หมอ = Doctor | ครู = Teacher'),
(5, N'Ordering Food', N'Beginner', N'Food',
   N'ขอเมนูหน่อยครับ ผมขอผัดไทยหนึ่งจาน และน้ำส้มหนึ่งแก้ว ไม่เผ็ดนะครับ เช็คบิลด้วยครับ อร่อยมากครับ',
   N'Menu please. One plate of Pad Thai and one orange juice. Not spicy please. Check please. Very delicious!',
   N'เมนู = Menu | ผัดไทย = Pad Thai | จาน = Plate | แก้ว = Glass | เผ็ด = Spicy | เช็คบิล = Check/bill'),
(6, N'Weekend Plans', N'Intermediate', N'Travel',
   N'สุดสัปดาห์นี้ผมจะไปเที่ยวเชียงใหม่ ผมจะขึ้นเครื่องบินตอนเช้า พอถึงแล้วจะไปเช็คอินที่โรงแรม หลังจากนั้นจะไปเดินเที่ยวในเมืองเก่า',
   N'This weekend I will travel to Chiang Mai. I will fly in the morning. After arriving I will check in at the hotel. Then walk around the old city.',
   N'สุดสัปดาห์ = Weekend | เที่ยว = Travel | เครื่องบิน = Airplane | โรงแรม = Hotel | เมืองเก่า = Old city'),
(7, N'A Visit to the Doctor', N'Intermediate', N'Family',
   N'วันนี้ผมไม่สบาย ปวดหัวและเจ็บคอ ผมไปหาหมอที่โรงพยาบาล หมอบอกว่าเป็นหวัด ต้องกินยาวันละสามครั้ง',
   N'Today I am not well. Headache and sore throat. I see the doctor at the hospital. The doctor says it is a cold. Take medicine three times a day.',
   N'ไม่สบาย = Sick | ปวดหัว = Headache | เจ็บคอ = Sore throat | โรงพยาบาล = Hospital | หวัด = Cold | ยา = Medicine'),
(8, N'Thai Culture', N'Intermediate', N'Travel',
   N'ประเทศไทยมีวัฒนธรรมที่น่าสนใจมาก คนไทยนับถือพระพุทธศาสนาเป็นส่วนใหญ่ ประเพณีสงกรานต์เป็นเทศกาลที่สนุกที่สุด',
   N'Thailand has very interesting culture. Most Thai people follow Buddhism. Songkran is the most fun festival.',
   N'วัฒนธรรม = Culture | นับถือ = Believe in | พระพุทธศาสนา = Buddhism | ประเพณี = Tradition | สงกรานต์ = Songkran | เทศกาล = Festival');
SET IDENTITY_INSERT Courses OFF;
