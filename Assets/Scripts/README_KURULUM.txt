COMPETITIVE CHORES - MVP 1 KURULUM

Bu paket ilk çevrimdışı prototipi içerir:
1. Ebeveyn görev ekler.
2. Çocuk görevi tamamlandı olarak gönderir.
3. Ebeveyn onaylar veya reddeder.
4. Onaylanınca XP ve jeton eklenir.
5. Veriler PlayerPrefs içinde yerel olarak kaydedilir.

DOSYALARI EKLEME
- Zip içindeki Assets/Scripts klasörünü Unity projenizin Assets klasörüne kopyalayın.
- Unity'nin scriptleri derlemesini bekleyin.
- Console penceresinde kırmızı hata kalmamalıdır.

GEREKEN PREFABLAR
1. ChildQuestCard
   - ChildQuestCardUI bileşeni
   - Başlık TMP Text
   - Açıklama TMP Text
   - Ödül TMP Text
   - Durum TMP Text
   - Button
   - Button içindeki TMP Text
   Button OnClick: ChildQuestCardUI.Submit

2. ParentApprovalCard
   - ParentApprovalCardUI bileşeni
   - Başlık TMP Text
   - Açıklama TMP Text
   - Ödül TMP Text
   - Onayla Button
   - Reddet Button
   Onayla OnClick: ParentApprovalCardUI.Approve
   Reddet OnClick: ParentApprovalCardUI.Reject

SAHNEDE GEREKENLER
- Systems isimli boş GameObject:
  - LocalDataService
  - NavigationUI

- ParentPanel:
  - ParentPanelUI
  - Görev adı, açıklama, XP ve jeton TMP InputField'ları
  - Görev Ekle butonu
  - Onay listesi Scroll View/Viewport/Content
  - Boş liste yazısı
  Görev Ekle OnClick: ParentPanelUI.AddQuest

- ChildPanel:
  - ChildPanelUI
  - Seviye, XP ve jeton TMP Text'leri
  - Görev listesi Scroll View/Viewport/Content
  - Boş liste yazısı

- Üst menü:
  - Ebeveyn Button -> NavigationUI.ShowParentPanel
  - Çocuk Button -> NavigationUI.ShowChildPanel

NOT
PlayerPrefs şifreli değildir. Bu yalnızca çevrimdışı prototip içindir.
Çevrim içi sürümde hesap, görev, ödül ve bakiye işlemleri sunucu/Firebase
üzerinden yapılmalıdır.
