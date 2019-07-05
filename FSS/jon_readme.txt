
Den här länken är jättehemlig:
  https://partner.microsoft.com/en-us/dashboard/windows/overview
  
Verkar vara en bra länk:
  https://developer.microsoft.com/en-us/windows/support

Mer om hur man gör addons, informera användaren om att uppdateringar finns och annat smått o gott:
  https://docs.microsoft.com/en-us/windows/uwp/packaging/self-install-package-updates#download-and-install-package-updates-with-the-users-permission

Jag publicerade reklamkampanjen på facebook den 3/7, den ska godkännas först. Jag har en 10 euro kredit, så jag ska inte betala en krona för det:
  Use your €10 credit
  Your €10 credit will be applied to your ad account when you boost a post on this Page. Offer expires 4 Jul 2019, 23:40.
  
  Visar ens pågående annonskampanjer:
    https://www.facebook.com/adsmanager/manage/ads
    
  <-DONE: Kolla att appen publicerats och går att installera!
    <-Allt fungerar! Men jag glömde ändra versionsnr i about-boxen!
  <-DONE: Kolla att annonsen är ute och fungerar! Se skärmdumparna. :) 
    DONE: Fixa så skärmsläckaren klarar alla upplösningar (min skärm) och lägg upp. 
      <-Gör en version med fler rutor och anpassad för lägre framerate, och en med större rutor och högre framerate. Den med större rutor behöver inte snurra. 
      <-Lägg upp en renskalad exempelkod också, som bara har en studsande boll. :) (erik gör det)

todo: kopiera över skärmsläckarens nya kod till E:\Use\Programming\CSharp\ScreenSaverX\FSS
todo: facebook pixel:
https://www.facebook.com/help/651294705016616

Ny submission version 1.1 ivägskickad 1/7 (natten till) med alla de viktigaste buggfixarna. 
  <-Version 1.1.4.0 i appxpackages. (1.1.5.0 eftersom jag totalhavererade katalogen och fick bygga nytt, ingen skillnad)
  <-Ny submission igen, den failade med att de inte tillåter donate-addons, en addon ska visst vara en produkt som ger något för kunden. Jag tog bort donate-knappen tills vidare! Version 1.1.6.0 i appxpackages.
  <-Gick igenom! Publicerad 2/7. 

Appen publicerad 6/6 på Sveriges nationaldag. :) 
	https://www.microsoft.com/store/apps/9P9WSPB7JZQR
  
Jag skickade iväg en ny submission den 29/5! 95% av grejerna fungerar som de ska, så det var sannerligen tid.
  <-Version 66 i appxpackages.
  <-FIXAT: DU! De kan mycket väl ha missförstått iom att appen lägger sig i slorf-fältet. 
    Du får nog ha det där lilla minimize-meddelandet även när appen startar. Men den kan visas lite kortare tid, 
    och med ett lite annorlunda meddelande.

BUGG: Bugg i javascriptet; det pausar och så nu ju, men tiden har ändå gått sedan den minimerades. Då är plötsligt samtliga prickar uråldriga och överlever fint på sig själva! 
  <-Det vore verkligen synd att skeppa iväg detta! Fixen är så klart att spela in tiden scriptet varit pausat, det har vi redan löst en gång i tiden.

{
  DONE: OBS! Du måste använda reklampengarna på facebook! Tisdag. Det är antalet användare som är viktigt att få upp nu. Steget därefter är att skriva ett betal-plugin med värdefulla funktioner.
  
  Forum och hemsida:
  app.madskullcreations.com/yoss är hemsidan
  app.madskullcreations.com/forum är forumet.

  TODO: facebook-ikon för forumet. När jag länkar till forumet får jag ingen ikon.
  DONE: icon, bild och donate på toppen av forumet!
    OBS: Cachen måste du tömma när du bygger i htmleriet: forum/cache/production, bara töm katalogen.
    forum/styles/purplexicon/template innehåller all html.
    forum/styles/purplexicon/theme all css.
    TODO: Bilden yoss forum måste vara bredare för fullskärmsbredd. 
    TODO: Ta ut oroterade kvadratisar från skärmsläckaren som du kan ha som bakgrund på vissa delar av hemsidan.
      <-Texten ska då ha en svart mjuk bakgrund, en css-soft svart.
  
  TODO: Texten som förklarar att ett inlägg behöver granskas måste också förklara att koden måste granskas och att det kan ta lite tid. Det bästa vore ifall alla inlägg med tillagda filer kan sättas åt sidan och alltid granskas, medan vanliga inlägg inte behöver granskas så fort användaren gjort sisådär 10 inlägg.
  
  TODO: Filmen skulle kunna blura ihop med början igen, i slutet alltså, så det ser ok ut när den loopar. Alternativt svartna och sen fada upp igen. (innebär förstås att den fadar upp i början.)
  
  ONGOING: Google adsense är aktiverat, script inlagt på madskullcreations.com och app.madskullcreations.com.
    Det ska visst "aktiveras" först, så kolla imorgon. Den säger att den lägger in reklam själv, ska bli intressant att se hur den gör det.
      <-TODO: Den gnällde över att sidan inte har nåt innehåll.. :D De har lite rätt i det. Jag håller på att försöka få rätsida på det... 
    OBS: Den ville inte acceptera subdomäner, ska bli intressant att se hur jag ska stoppa in reklam endast på
    app.madskullcreations.com...
    https://www.google.com/adsense/new/u/0/pub-8939899613488061/home
    Att lägga till en subdomän:
      https://support.google.com/adsense/answer/9130110?hl=en
    Att göra en xml sitemap:
      https://www.seo-guide.se/xml-sitemap
    Den här sätter poäng på en sajt:
      https://domainstats.com/madskullcreations.com
    
  
  DONE: Inlägg som förklarar hur man kopierar och redigerar javascriptet.
  DONE: Ett sticky inlägg som förklarar hur ett javascript ska laddas upp. 
  DONE: paypal donate button på yoss hemsida.
  
  NODO: alla js-filer hamnar i ... ouch. forum/files, men filen får ett randomiserat filnamn!
    Däremot är den inte packad eller så. Antar att jag kan fråga forumet efter samtliga filer och få en lista. 
    <-Tanken är att det ska vara lätt att ladda ner ett javascript ifrån en lista. 
      ..Samtidigt måste det gå att komma in i forumet till det inlägget som gjorts, annars blir inte forumet särskilt levande. 
        [SKÄRMDUMP] | [LINK TO FILE] | [LINK TILL INLÄGG] | [DATUM FÖR INLÄGG]
        <-Hur fan ska de kunna lägga upp en skärmdump..? Det är inte lätt det här. 
          Jag kan göra det manuellt men hur kul är det.
          YEP: DET FÅR DUGA MED FORUMET SÅ LÄNGE. 
          DONE: Sidan uppsnyggad och leder till forumet.
  DONE: Och så en stilig länk till microsoft store.
  FIXAT: Forumet hamnar inte i google stats!
    Via detta praktiska plugin:
    https://www.phpbb.com/customise/db/extension/googleanalytics/
  LATER: Reklam! Det finns ett plugin i phpbb, men jag skulle gärna ha reklam från google.
  DONE: Forumet ska ha en kategori till, "Uploads" och där ska folk lägga upp sina grejer.
  
  AVVAKTA: Paypal donate knapp och länkar ska innehålla användarens session id, och vid fullföljd betalning återkommer de till yoss_thankyou, som ska kunna få det i retur från paypal. 
  Sedan ska man kunna petta paypals api med detta och få ut användarens email.
    <-Appen kan också skicka med unikt id för användaren, på så vis kopplas allt rätt direkt. 
    <-Avvakta för de kan faktiskt klicka på donate på hemsidan lika gärna, och detta arbetet är rätt jädra stort!
}

DONE: länka lite. 
  https://www.facebook.com/madskullcreations
  Latest, most gruesome app ever released. Take a look: 

{
  Till version 1.2 !!  
  
  TODO: Versionshantera i bitbucket för helsicke!
  
  TODO: Man kan titta på GPU-användningen. Om den är hög betyder det att video eller ett spel är igång.
  
  AVVAKTA: Donate-knapp som leder till paypal. Se kommentarer i sektionen för hemsida.
  
  TODO: Statistiken i windows store visar att 27 krascher pga denna exception har hänt de senaste 30 dagarna (1 juli nu)
    clr_exception_system.io.filenotfoundexception_clrsetup_missingassembly_cefsharp.core.dll_8007007e_your_own_screen_saver.exe!unknown
    https://partner.microsoft.com/en-us/dashboard/analytics/reports/apphealth/details?productId=9P9WSPB7JZQR&failureHash=d0364c43-bcff-95e7-7534-918f53dd32b8&viewSelected=l72h
    
    <-Det finns en "Stack trace" som inte fungerade just när jag provade.

  En tänkbar release-text, men inte till denna release:
      Thank's for the overwhelming support! This new release fixes a few disturbances in the force, and makes it easier to download new screen savers. We also introduce the possibility to buy the addon "Coder's feature box" which let you access loads of interesting things in your computer, some examples; your contact list, events in your agenda (kalendern), and more. See full feature-list in the addon, available from inside the app.

}

{
  Till version 1.1 !!
  
  Whats new in this version:
    The edit javascript button sometimes tried to execute the javascript, now your favorite text editor always open the file!
    The settings-window now scale correctly in different resolutions.
    If the screen saver is already running, starting it again from the start menu does no longer start a second instance.
    A friendly first time use window pops up when you start the screen saver the first time, explaining some good to knows.   
  
  DONE: Alla fönsters startposition är CenterScreen. (SettingsForm och WelcomeForm that is)
  
  FIXAT: SKALAN FÖR HELVETE! 
    Björn kör i 125% och knappjävlarna syns inte!!
    MEN den kör fel i 100% också på hans dator.
    Upplösning: 1920x1080 ... inget konstigt alltså..
    https://social.msdn.microsoft.com/Forums/en-US/430211b1-56fe-4119-a9aa-f6174b3c3bf0/odd-results-with-winform-scaling-and-varying-system-dpi-settings?forum=winforms
      
    <-Öppna filen SettingsForm.Designer.cs, InitializeComponent(), scrolla ner till // SettingsForm (rad 304 just nu)
      kolla:
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      <-Det ska vara (6F, 13F) enligt flera källor på nätet, motsvarar tydligen 96DPI.. 
    <-LÖSNINGEN: Kapitulerar. Flera fixar i SettingsForm:
        1. Fönstret går att resiza nu.
        2. Alla knappars och elements Anchor är Top,Left.
        3. AutoScaleMode är (återigen) ändrad till Font, på samtliga Forms i projektet.
        4. AutoScroll är true, så det skapas räliga scrollbars ifall element är dolda.
        5. AutoScrollMargin är 0;20, så det skapas lite plats längst ner ifall det finns en scrollbar.
        6. AutoSize är false! Den ska inte försöka anpassa sig till sitt content, det kan den ändå inte.
      
  DONE: Sökordet "yoss" måste finna skärmsläckaren på windows store!
  DONE: En already-started-check, för det går att starta den igen och igen från startmenyn, vilket är lite dumt.
  DONE: Det verkar kunna fungera till W10S rätt enkelt:
    Please be sure to test your app for Windows 10 S: https://docs.microsoft.com/windows/uwp/porting/desktop-to-uwp-test-windows-s

    We could not test your app on Windows 10 S because primary or secondary functionality did not work.
              [upload your coolest creations or download other great screen saver codes]
    Steps to reproduce: 
    1. Launch the app, 
    2. Click "settings", 
    3. Click "Edit javascript", 
    4. Notice that an error message is displayed which states "Unhandled exception has occurred in your application. If you click Continue, the application will ignore this error and attempt to continue. If you click Quit, the application will close immediately."

    Tested Devices: (Win 10 S) Microsoft Surface Laptop, High Performance Desktop  
   
    DONE: Installera virtual machine:
      https://docs.microsoft.com/sv-se/windows/msix/desktop/desktop-to-uwp-test-windows-s
      https://www.onmsft.com/how-to/how-to-install-a-virtual-machine-on-windows-10-using-hyper-v-now-even-easier-with-quick-create
      Starta Hyper-V Manager, starta sen windows 10 därifrån. (det tar upp hela c-hårddisken..)
      DONE: Ställa in att den ska köra windows 10 s.
        <-lennryd1 som lösenord för kontot.
        C:\Users\jonle\Downloads\Windows10STestPolicies
        <-Se Readme där.
        <-Tyvärr får jag inte samma fel som de säger att de får. Min app startar inte ens.. 
          1. DONE: Installera vs2019 där med..
          2. DONE: Kopiera över screen savern 
          3. ...och debugga.
            <-FIXAT: Den krashar för den verkar sakna cefsharp. Minns inte om jag manuellt flyttade över de satans filerna... 
            
          Q. FIXAT: Det verkar ha varit att en vanilla installation av windows 10 försöker KÖRA js filer, och när man trycker Edit javascript så kör den Process.Start() med filnamnet och lät windows välja vad den skulle göra. Fixen var helt enkelt att säga "EDIT" i körparametrarna, och så visste windows att man ville redigera filen!
              
  DONE: En donate-knapp inne i appen:
    https://docs.microsoft.com/en-us/windows/uwp/monetize/in-app-purchases-and-trials
    DONE: Donate-knappen ska öppna upp ett nytt fönster med addon-beskrivningen, pris etc. samt en knapp "Sounds nice - Donate".
    
  DONE: Jag har skapat en Durable add-on i partner.microsoft.com med följande Product ID:
    9P9WSPB7JZQR_DONATE
    Den är certifierad och färdig.
    Store ID är 9MZ8C7S1CRC4 vilket också är det id man använder med RequestPurchaseAsync().
    
  DONE: En badge eller så måste fixas till hemsidan och store:
    https://developer.microsoft.com/en-us/store/badges
    https://docs.microsoft.com/en-us/windows/uwp/design/style/app-icons-and-logos#microsoft-store-listing-image
}

{
  LATER: Om man dödar med alt+F4 så ligger cefsharp och allt kvar ändå. Startar man om appen så är det två processer igång, sen tre..
    <-Skit samma! Den SKA trigga FormClosed eventet, men gör det inte. Så jag är lite out of luck här. 
  LATER: En alert() i en loop samt skärmsläckarens ontopofall gör att man nästan måste döda windows för att stänga ner!
    <-Jag var tvungen att få fram startmenyn och AVINSTALLERA appen för att döda den, ctrlaltdel-fönstret låg under skärmsläckarens!! 
      Kryssrutan i appen har inte heller fokus.. 
      <-Se denna:
        https://stackoverflow.com/questions/41748935/issue-avoiding-js-alert-in-cefsharp-browser
  
  FIXAT: Knappen Reload laddar inte om filen, startar bara om med samma fil som ligger i minnet!
  DONE: Skalningen måste testas och fixas.
    <-Microsoft multiplicerar allt i mina fönster med skalan, och därmed ser allt bra ut. 
      (ingen jävla aning varför det såg så fel ut för några versioner sedan..)
    <-Jag ändrade AutoSize till true! I settings-formuläret. AutoScaleMode är satt till DPI
      Screensaverns fönster har AutoScaleMode satt till Font.. 
      <-AutoSize ser ut att fixa biffen.
      <-YEP: Kanske bäst att inte blanda?! Jag ändrade så att båda fönstren använder AutoScaleMode satt till Font,
          och det verkar fungera bättre.
      <-Jag bytte AutoScaleMode till DPI överallt, och nu verkar det klara av alla skärmar och alla procenter!
        <-MEN INTE EN OMSTART!
          <-FIXAT: 
            AutoScaleMode: DPI
            AutoSize: False
            AutoSizeMode: GrowOnly
            <-Dessa tre inställningar, i varje fall de två första ser till att det fungerar. Även efter en omstart.
  DONE: Dubbelkolla att javascriptets minimize och de eventen fungerar! Skriv ut det i en div, alerts är så farliga.
  FIXAT: cefsharp fortsätter ta 15% när appen startar upp minimized. Kanhända har inte scriptet fått rätt event..
    <-Satte scriptet till att starta i pausat läge, så att focus-eventet kan aktivera det. Mkt bättre!
  DONE: Den måste starta minimized när den startar med windows!
    <-YEP: Den startar nu alltid minimized, användaren får stå ut med det ifall hen startar manuellt från startmenyn..
    <-Nästa blir att få den att begripa att den är minizmied, så js unte kugger ich tuggar. :) (bra vietnamesisk film på tv)

  FIXED BUG: Checkboxen bryr sig inte om det faktiska värdet, den är alltid icheckad. 
    (dialogrutorna visar däremot rätt värden)
    <-FIXAT. Såvitt jag kan se har det fungerat nu de senaste gångerna.

    1. FIXAT: Det går knappast att redigera och spara javascript-filen där den nu ligger. 
        Man borde kunna välja sin egen fil via en filväljare. 
        <-FIXAT: JAG KAN, men det beror garanterat på att jag ändrat rättigheterna för den katalogen!
          Ta bort mig själv igen.
    2. FIXAD BUGG: När man klickar på Boot the matrix så frågar den helt felaktigt ifall man vill döda skärmsläckaren,
       men går sedan korrekt in i fullskärmsläge. Klickar man då på settings så öppnas ännu ett settings-fönster,
       dvs. 2 öppna.
    3. TODO: Ha en skärmsläckar-variant till för nerladdning, men detta kan du fixa efter ny submission. (så du får nerladdningen på plats.)
      -Här borde en länk från settings-fönstret finnas till download! 
      -upload likaså, den borde i princip posta javascript-filen den har 'at hand', dvs. inladdad.
       ..jag måste givetvis kontrollera js-filen manuellt först. 
       Det måste också finnas en rapportera-knapp.
}

DONE: Ikoneri för appen, och en microsoft badge att ha på hemsidan:
  https://developer.microsoft.com/en-us/store/badges
  https://docs.microsoft.com/en-us/windows/uwp/design/style/app-icons-and-logos

DONE: Länkar som funkar: (nåtsånär)
  https://app.madskullcreations.com/yoss
  https://app.madskullcreations.com/yoss_download_app
  https://app.madskullcreations.com/yoss_download_templates
  https://app.madskullcreations.com/yoss_upload_template
  https://app.madskullcreations.com/contact
  https://app.madskullcreations.com/yoss_privacy_policy

DONE: Dessa tre har jag lagt in i submission:
  https://app.madskullcreations.com/yoss
  https://app.madskullcreations.com/contact
  https://app.madskullcreations.com/yoss_privacy_policy
  
    Privacy Policy
    The application "Your Own Screen Saver" does not save any personal data in any way.
    
    If you decide to upload your work (javascript) to the server, any code and text in the file will become public. You acknowledge sharing your work with all people for the greater good. 
    
  <-yoss_layout.ctp, ha en default bakgrundsbild som består av ett rutnät från skärmsläckaren som tilar fint. 
    Stäng av videon på små enheter, se om du inte kan stänga av laddningen till o med!

OBS: Jag ger upp. Det går inte. Att ens försöka göra en appxmanifestfitthål fil rätt och lägga den i rätt projekt, och förstå vad som är rätt att lägga på rätt ställe är RÄTT SVÅRT. 

Efter tre (!) dagars mailkonversation (forum) med microsofts folk, fyra eller fem tjatiga trådar skapade där jag försökt förklara problemet på sjuttioen olika sätt, så har jag fått in Windows namespace i mitt projekt. Här är stegen för hur man gör det:
  1. Installera Windows Kits 10. (C:\Users\jonle\Downloads\Windows Kits\10\WindowsSDK)
      Filen heter winsdksetup.exe.
      https://developer.microsoft.com/en-us/windows/downloads/windows-10-sdk
  2. Den lägger i all hemlighet upp filerna här: C:\Program Files (x86)\Windows Kits
      Framförallt sa den inget om det, det fick jag ju fråga i två dagar om.
      (Jo det står vid installationen om man läser jättenoggrant)
  3. Sen ska man helt logiskt länka till dessa filer: 
        C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETCore\v4.5\System.Runtime.WindowsRuntime.dll
        C:\Program Files (x86)\Windows Kits\10\UnionMetadata\10.0.18362.0\Windows.winmd
        <-Tänk på detta: FRÅGA INTE VARFÖR. Fråga framförallt inte var jag skulle läst mig till detta. Det tog 3 dars frågande att få reda på. Jag har ändå läst sjuttioelva olika how-to från microsoft, nånstans borde jag trillat över det.
  4. Tjo Tjim Hallonfitta! Nu går det att skriva Windows.ApplicationModel.tjolafräs i koden, och namespacet finns. 
  5. Slutsats: Microsoft VILL INTE att man ska göra det här.
 https://social.msdn.microsoft.com/Forums/windowsapps/en-US/8ef5070f-66ef-4ff1-960d-d75cf1c2015f/packageappxmanifest-not-working-with-proposed-change?forum=windowsstore

Här är sjuttioelva exempel som kan vara bra att titta på:
  https://github.com/microsoft/Windows-universal-samples/tree/win10-1507
  C:\Users\jonle\Downloads\Windows-universal-samples-win10-1507\Windows-universal-samples-win10-1507

LÄS IGENOM 100.000 GÅNGER:
  https://docs.microsoft.com/sv-se/windows/uwp/porting/desktop-to-uwp-prepare

OBS: Jag skickade iväg appen, submission. Får se vilka felmeddelanden jag får. 
  (sitter ju fast med att få in skiten i registret..)

Vanliga Windows forms applikationer ska man visst använda "Desktop Bridge" för:
  https://developer.microsoft.com/en-us/windows/bridges/desktop
  <-Vilket leder direkt till "Windows Application Packaging Project" som jag ju använt.

För att köra det som en service i windows..:
  https://www.howtogeek.com/50786/using-srvstart-to-run-any-application-as-a-windows-service/

Man KAN fortfarande lägga en genväg här:
  C:\Users\jonle\AppData\Roaming\Microsoft\Windows\Start Menu\Programs\Startup

regedit, här hamnar tydligen också grejer:
  Computer\HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run
  HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\Currentversion\Explorer\StartupApproved
  HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\Currentversion\Explorer\StartupApproved
  https://www.tenforums.com/tutorials/2944-add-delete-enable-disable-startup-items-windows-10-a.html
  https://superuser.com/questions/985724/how-can-i-delete-items-from-startup-list/1218948#1218948
  <-Du får söka efter FancyScreenSaver. 
  
  
  I en fil app.manifest, så anger man följande:
    <requestedExecutionLevel  level="requireAdministrator" uiAccess="false" />
    Då får appen den nivån, och windows frågar när den ska starta appen.
  
Analys:
  1. Ställ in värden i settings. Stäng av skärmsläckaren.
  2. Starta igen. Värdena har sparats någonstans och syns. 
  3. Avinstallera.
  4. Installera igen. 
  5. Värdena borta! De avinstallerades de också! Korrekt.
  6. Var i helvete sparas värdena? 
      <-Testa läsa in värdet från Run, nu har du en dublettvärde.

Analys 2: Nu använder jag HKEY_LOCAL_MACHINE istället.
  1. Starta appen. Den krashar och i banan/tomten.txt får jag en Access to the registry key 'blabla' is denied.
  2. Starta appen i adminläge. Windows frågar. Svara ja. 
  3. Nu ställer den in värdena fint. 
  4. Starta om appen, i normalt läge, nu kan den läsa in värdena fint. (men krashar direkt för den försöker skriva samtidigt)
    <-Så det fungerar med adminläge, OM jag använder HKEY_LOCAL_MACHINE. 
      HKEY_CURRENT_USER funkar fortfarande inte, för den lagrar skiten nån annanstans!!
  5. Detta löser inget alls, eftersom den fortfarande inte lagrar korrekt i
        Computer\HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run
        <-Det hjälper alltså inte ens med en elevated process! 
  
  Mycket intressant, men jag kan inte återskapa denna!: 
  Computer\HKEY_USERS\S-1-5-21-1271106563-3527758937-3053653637-1001\Software\MadskullCreations\FancyScreenSaver
    <-Buääh? 
      HÄR HAMNAR maxProcessorLoad och de andra värdena!!
        <-Well, det verkar vara från när jag kör den via visual studio..
          Yep, för efter en ny installation så finns inte värdena längre.
          Det verkar försvinna spårlöst.
          <-MEN VÄRDENA FINNS KVAR EFTER OMSTART AV APPEN.
            Så de 'hämtas' från registret på något jävla sätt som pyttemjuk vägrar tala om!!
      OBS: Nu avinstallerat, och denna borttagen.
            Det verkar som att även startup-slorfen är borta nu!
        Efter ominstallation så finns den _inte_ i startup, trots att den säger att den la in den utan problem.
      

Your Own Screen Saver.config
  https://docs.microsoft.com/en-us/dotnet/framework/configure-apps/index
  <-Detta fungerar också direkt ifrån visual studio, men INTE efter installation. 
  <-original, min är lite annorlunda och full med varningar. (denna med)
    <Package
    xmlns:desktop="http://schemas.microsoft.com/appx/manifest/desktop/windows10"
    IgnorableNamespaces="desktop">
      <Applications>
        <Application>
          <Extensions>
            <desktop:Extension
              Category="windows.startupTask"
              Executable="bin\MyStartupTask.exe"
              EntryPoint="Windows.FullTrustApplication">
              <desktop:StartupTask
                TaskId="MyStartupTask"
                Enabled="true"
                DisplayName="My App Service" />
            </desktop:Extension>
          </Extensions>
        </Application>
      </Applications>
    </Package>  
  
För att publicera en "vanlig" app så kolla in videon här:
  https://docs.microsoft.com/en-us/windows/uwp/porting/desktop-to-uwp-packaging-dot-net

  NU: OBS: Nu har jag ju en fungerande procedur. Så läs här: 
  {
    https://stackoverflow.com/questions/23812471/installing-appx-without-trusted-certificate
    
    För att kunna installera din app, måste du först instalera certifikatet:
      1. Högerklicka på .appxbundle filen och välje egenskaper.
      2. Välj Digital certificates fliken, markera, klicka på details.
      3. Klicka på View certicate.
      4. Klicka på Install certicate.
      5. Välj Local machine !!!
      6. Välj Place all certifactes in the following store !!! Browse
      7. Välj Trusted People !!! Spara.
      
    Nu ska det gå att installera appen!
    
    FIXAT: Den hamnar i startmenyn, men krashar när man försöker starta den!
      <-Se loggarna i microsoft Event Viewer. (Control Panel\System and Security\Administrative Tools)
          Exception Info: System.IO.FileNotFoundException
             at FSS.ScreenSaver..ctor(System.String)
             at FSS.Program.Main(System.String[])
      <-FIXEN: Jag la in en try-catch i Program.cs, och loggade allt i C://banan/tomten.txt,
          och tjo tjim kunde jag se vilka filer som saknades. Det var samtliga dller för cefsharp!
          Det i sin tur beror på en bugg i deras nuget, se nedan:
        
    För att cefsharps dll-filer och andra filer ska hamna i SAMMA katalog som skärmsläckarens exe-fil:
      <CefSharpTargetDir` Condition=" '$(CefSharpTargetDir)' == '' ">.</CefSharpTargetDir>
        <-Detta är en bugg i nuget-paketet för cefsharp. (kanske fixat i en senare version?)
          https://github.com/cefsharp/CefSharp/issues/2642
    
    FIXAT: Det funkar inte att få appen att starta med windows!
      Se högst opp i denna textfil.
      Här är en artikel om PRECIS DETTA:
        https://flashcast.dev/using-the-registry-from-a-universal-windows-platform-application/
        https://github.com/PaulaScholz/RegistryUWP/
      
  }
  
  {
    Capabilites i filen Package.appxmanifest:
      
    För att komma åt katalogen Documents:
      1. Skriv in denna raden i Package.appxmanifest:
        <uap:Capability Name="documentsLibrary"/>
      2. Ange minst en "File Type Associations" declaration i snygg-vyn för Package.appxmanifest.
          (i mitt fall .js)
      
    
  }
  
You can use CEF in a Desktop Bridge app: (Det är ju det jag gjort, den här länken är viktig)
  https://magpcss.org/ceforum/viewtopic.php?f=6&t=16135

--------

För att komma åt katalogen C:\Program Files\WindowsApps måste man ändra vem som äger den, jag ställde in "Authenticated Users" som ägare. 
  https://www.thewindowsclub.com/windows-8-metro-apps-folder-location
  <-Jag stängde av det igen för att verifiera att man inte får spara filer i den katalogen.
  
OBS: .appxbundle är som sagt en zipfil, och innehåller EXAKT samma filer som den slutgiltiga installationen i 
  C:\Program Files\WindowsApps\48472MadskullCreations.YourOwnScreenSaver_1.0.4.0_x86__syyyn8ad5a8mw
  !! 
  Med andra ord, mycket skitsnack och lite verkstad från pyttemjuk. Installern kopierar över katalogen och så är installationen färdig.
  
--------

Eftersom cefsharp har dller som uppför sig konstigt, mest för att de startar en annan exe-fil, så klagar WappPackagingProject.  

MSIX Packaging Tool ska tydligen ersätta "Desktop App Converter" som är gammal:
  https://docs.microsoft.com/sv-se/windows/msix/mpt-overview

Ett alternativ som verkar fungera är alltså att "porta" en desktop app: 
  https://docs.microsoft.com/sv-se/windows/uwp/porting/desktop-to-uwp-root
  
Dessa pratar om en helt annan lösning: (använda ie...)
https://stackoverflow.com/questions/24156023/is-it-possible-to-use-chromium-embedded-framework-cef-inside-windows-store-app  

Mer att läsa här:
  https://docs.microsoft.com/sv-se/windows/uwp/porting/desktop-to-uwp-run-desktop-app-converter#optional-parameters

1. Starta DesktopAppConverter
      
2. Kör kommandot:
  OBS: Det finns ingen installer! Då anger man path via Installer, samt AppExecutable. 
    Se https://docs.microsoft.com/en-us/windows/uwp/porting/desktop-to-uwp-run-desktop-app-converter#no-installer-conversion
    
  DesktopAppConverter -Installer E:\Use\Programming\CSharp\ScreenSaverX\FSS\bin\x64\Release\ -AppExecutable FSS.exe -Destination E:\Use\Programming\CSharp\ScreenSaverX\FSS\slorf -PackageName Hamster -Publisher "CN=Madskull Creations" -Version 1.0.0.0 -Makeappx -Verbose -Sign

  Med min nyckel:
  DesktopAppConverter -Installer E:\Use\Programming\CSharp\ScreenSaverX\FSS\bin\x64\Release\ -AppExecutable FSS.exe -Destination E:\Use\Programming\CSharp\ScreenSaverX\FSS\slorf -PackageName "YourOwnScreenSaver" -Publisher "CN=E2A96497-0043-4688-BDC5-F9D656F015E6" -PackagePublisherDisplayName "Madskull Creations" -Version 1.0.0.0 -Makeappx -Verbose -Sign -Verify
  
  DesktopAppConverter -Installer E:\Use\Programming\CSharp\ScreenSaverX\FSS\bin\x86\Release\ -AppExecutable FSS.exe -Destination E:\Use\Programming\CSharp\ScreenSaverX\FSS\slorf -PackageName "YourOwnScreenSaver" -AppId "YourOwnScreenSaver" -AppDisplayName "Your Own Screen Saver" -Publisher "CN=E2A96497-0043-4688-BDC5-F9D656F015E6" -PackagePublisherDisplayName "Madskull Creations" -Version 1.0.0.0 -Makeappx -Verbose -Sign -Verify

HappyTestApp:
  DesktopAppConverter -Installer C:\Users\jonle\source\repos\HappyTestApp\HappyTestApp\bin\x86\Release\ -AppExecutable HappyTestApp.exe -Destination C:\Users\jonle\source\repos\HappyTestApp\slorf -PackageName "HappyTestApp" -Publisher "CN=E2A96497-0043-4688-BDC5-F9D656F015E6" -PackagePublisherDisplayName "Madskull Creations" -Version 1.0.0.0 -Makeappx -Verbose -Sign -Verify
  
  DesktopAppConverter -Installer C:\Users\jonle\source\repos\HappyTestApp\HappyTestApp\bin\x86\Release\ -AppExecutable HappyTestApp.exe -Destination C:\Users\jonle\source\repos\HappyTestApp\slorf -PackageName "HappyTestApp" -Publisher "CN=E2A96497-0043-4688-BDC5-F9D656F015E6" -PackagePublisherDisplayName "Madskull Creations" -Version 1.0.0.0 -Makeappx -Verbose -Sign -Verify
  
  
  <-Funkar inte. Ingenting fungerar. Se min fråga på deras forum här:
    https://social.msdn.microsoft.com/Forums/en-US/284c0155-525c-4012-a2d1-7af7687beeed/how-to-make-desktopappconverter-create-a-correct-identity-name?forum=windowsstore
  
  <-Viktigt med sökvägarna och exefilen, samt att destination ligger utanför bin-katalogen vad det verkar.
    Makeappx är ett test, men verkar skapa bilderna som makeappx gillar att ha, samt varningarna kring dem.
  <-Den sista parametern, Verify, är ju viktig! Då får du en valideringsrapport gjord, och du slipper tanka upp den på microsofts partnersida.
  <-Alla parametrar förklaras här:
      https://docs.microsoft.com/en-us/windows/uwp/porting/desktop-to-uwp-run-desktop-app-converter#command-reference
    
3. Det skapas nu en Hamster.appx fil i E:\Use\Programming\CSharp\ScreenSaverX\FSS\slorf\Hamster som är en installationsfil. 

Att fixa: 
  1. det går inte att installera för signeringen är kass. (den borde ju använda windows store nyckeln jag fått, hur ställer man in det?)
    <-DONE: Nu använder den windows store nyckeln, och det fungerar på partner-sidans valideringssida!
      TODO: Det finns ett otal märkliga fel där fortfarande.
        Klicka på Submissions->Submission 1->Packages, så får du upp fel-listan. 
        (om inte, skicka upp YourOwnScreenSaver.appx igen.)
  2. Namnet på installern. :) 
  3. Ikonen är S:et, det ska vara rätt bild, du får trixa i projektet.
      OBS: Den använder alltså inte WappPackagingProject. 
      
OBS: Gör det x86, eftersom x64 på nåt konstigt vis är reserverat för speciella typer av appar..
  https://docs.microsoft.com/en-us/windows/uwp/packaging/device-architecture
      
OBS: Jag blev rekommenderad att göra det hela manuellt: (vilket absolut inte fungerade)
{
  https://docs.microsoft.com/en-us/windows/uwp/porting/desktop-to-uwp-manual-conversion
  
  cd C:\Users\jonle\source\repos\HappyTestApp\HappyTestApp
  makepri createconfig /cf priconfig.xml /dq en-US
  makepri new /pr C:\Users\jonle\source\repos\HappyTestApp\\HappyTestApp /cf C:\Users\jonle\source\repos\HappyTestApp\HappyTestApp\priconfig.xml
     <-Dessa två skapar priconfig.xml respektive resources.pri.
     
  Kör: 
  "C:\Program Files (x86)\Windows Kits\10\bin\10.0.17763.0\x64\makeappx.exe" pack /d C:\Users\jonle\source\repos\HappyTestApp\HappyTestApp /p C:\Users\jonle\source\repos\HappyTestApp\HappyTestApp\blargh\kiss
     <-Nu hittar den AppxManifest.xml som du skapat "manuellt" (kopierat den DesktopAppConverter skapade)
  
  Sedan fungerar det inte så klart..
}
     
OBS: En .appx är en vanlig zip-fil...
48472MadskullCreations.HappyTestApp
12345my_company_name.HappyTestApp
------------

Slänga upp på microsoft store: 
  https://partner.microsoft.com/en-us/dashboard/windows/overview
    <-Översikt över dina reserverade produktnamn.
      Här kan du skicka iväg .appx filen för att se vilka skumliga fel de ger dig.

------------

Signering: (OBS: hur signerar jag med microsoft stores nycklar?)

  Höha!! Klicka fram Account Settings på partner-sidan, så får du fram "Windows Publisher ID"
    https://partner.microsoft.com/en-us/dashboard/account/management
    Seller ID                   27440240
    Windows publisher ID        CN=E2A96497-0043-4688-BDC5-F9D656F015E6
    Windows Phone publisher ID  c047556b-7885-4dff-9aa8-a356bbd3b5f8
    Publisher display name      Madskull Creations
    

Den här artikeln beskriver tekniken, idén, användningen etc. och avslutar artikeln med "The publisher can now begin signing and distributing software on the Internet."
  <-Vilket får mig att tänka att Microsoft Store är en PUBLISHER, så de kan signera och distribuera min mjukvara!
    Det är i princip det jag tror de gör också, så jag ska inte behöva köpa en signatur själv.
https://docs.microsoft.com/en-us/previous-versions/windows/internet-explorer/ie-developer/platform-apis/ms537361(v=vs.85)

------onödigt------

Så här skapar man en self-signed certificate: (det du redan gjort, men på ett nytt sätt)
  https://docs.microsoft.com/sv-se/windows/uwp/packaging/create-certificate-package-signing
  http://woshub.com/how-to-create-self-signed-certificate-with-powershell/
  
1. Starta Windows Powershell genom att skriva det i söken som inte har ett namn men ligger bredvid windows startmeny. Som admin.
2. Skriv 
    New-SelfSignedCertificate -Type Custom -Subject "CN=Hamster, O=Hamsternose, C=US" -KeyUsage DigitalSignature -FriendlyName "Fancy Fancy fancy" -CertStoreLocation "Cert:\LocalMachine\My" -TextExtension @("2.5.29.37={text}1.3.6.1.5.5.7.3.3", "2.5.29.19={text}")

Nu skapas certifikatet.

3. Skriv certlm och tryck retur.
4. Nu ska Hamster-certifikatet finnas under Personal/Certificates.

Men det är fortfarande inte trusted...
