
Den här länken är jättehemlig: (mina submissions är här)
  https://partner.microsoft.com/en-us/dashboard/windows/overview
  
Microsofts forum:
  https://social.msdn.microsoft.com/Forums/en-US/home
 
NU: Fråga: "Jag har fyllt i rutan men det syns inte" Svar: "Fyll i rutan så syns det." FFS!! https://social.msdn.microsoft.com/Forums/en-US/e1f42109-6ba9-4278-995e-fca8b79e36c6/publishing-update-to-app-whats-new-is-not-shown?forum=partnercenterapi 
Jag ställde om frågan här, omformulerad:
https://social.msdn.microsoft.com/Forums/en-US/72323b6a-7deb-4366-9de0-02eb9570ed77/this-calling-device-type-is-not-allowed-to-perform-the-operation?forum=partnercenterapi

{
  Xbox!
    https://docs.microsoft.com/sv-se/windows/uwp/xbox-apps/
    https://docs.microsoft.com/sv-se/windows/uwp/xbox-apps/getting-started
      <-Här! Go on!! :) Det är ljusår enklare än nintendo. :) 
      <-Videon här är guld värd.
    
  Registrerade ett ID@Xbox developer konto här:
    https://www.xbox.com/en-US/developers/id/apply  
    Med jonlennryd@madskullcreations.com adressen.
    
  https://account.microsoft.com/
    Med jonlennryd@yahoo.se adressen.
    Detta är det vanliga kontot som jag också loggar in med på partner-centret och forumen.
    
  SVAR PÅ FRÅGAN HUR MAN SKAPAR ETT xbox test account: https://social.msdn.microsoft.com/Forums/en-US/86bcc99e-9dcf-452b-a31d-f1e1132ed8b0/create-an-xbox-test-account-not-working?forum=partnercenterapi
  HOWTO: https://docs.microsoft.com/en-us/gaming/xbox-live/xbox-live-sandboxes
  VAR: https://partner.microsoft.com/en-us/xboxconfig/enablecreators?appid=9P9WSPB7JZQR
    <-Man ska klicka på Services->Xbox Live i partner-center under your own screen saver projektet.
      Sedan klickar man på Enable. 
      Så här!! Products->Your Own Screen Saver->Services->Xbox Live
  DONE: 
    Blir inte klok på det, men antar att det är pilligt bara..:
    <-Jag loggade slutligen in med mitt existerande xbox konto...
      https://partner.microsoft.com/en-us/xboxconfig/configurecreators?appid=9P9WSPB7JZQR&scid=00000000-0000-0000-0000-00007ddd0547&sandbox=ZZPWFK.58
      
  NOTE: Det funkar att köra och debugga en UWP app! Skapar man ett sånt projekt i visual studio så är det bara att välja "Remote Machine" vid den gröna kör-pilen, välja xboxen och sedan köra. Mycket najs.
    <-TODO: Få samma sak att fungera med Desktop Bridge.
      
  NU: Har installerat developer mode på xboxen, men det verkar som jag måste vänta på att de godkänt min ansökan, det är flera grejer som bara inte fungerar. Ska väl få ett mail så småningom.. (det är ju faktiskt söndag idag)
    <-Det har med ID@Xbox att göra. Jag har fått ett välkomstmail där de specar stegen, så vänta in fler mail.
    <-Jag har signerat kontraktet den 24/7 !! Nu ska väl material trilla in.
  
  NU: Installera XBox Dev Mode Companion på pcn, via microsoft store.
    <-Men det går inte att ansluta.
      <-Jo, nu några dar senare så går det plötsligt. Men den krashade.
    
    Detta funkar däremot via browsern:
      https://xboxone:11443
      admen
      Snorlax
      <-OBS: Man kan ladda upp appxbundles härigenom, då installeras det fint! 
        <-Nästa steg är visual studio:
          1. Debug->Other debug targets->Debug installed app package
          2. Välj remote machine! Hitta din xboxone.
          3. Nu tar det en stund tills den fyllt listan med appar. (Installed App Packages)
          4. Välj din skärmsläckare.
          5. Start.
          <-Här får jag ett felmeddelande:
              "Unable to activate Windows Store app '48472MadskullCreations.YourOwnScreenSaver_syyyn8ad5a8mw!App'. The activation request failed with error 'This app does not support the contract specified or is not installed'."
        <-DONE: Kompilera endast x64, och se till att ccefsharp är x64 med! (Nu har jag kopierat x86 manuellt eller nåt sånt)
        <-NOPE: Försökte göra ett debug-appxpackage, men man får endast göra release där. Vilket får mig att undra om det ens _går_ att debugga ett installerat package enligt ovan..
    
      Gick inte att skapa xbox live test account här heller:
        jonlennryd@xboxtest.com
        samma som mac
      
      Frågade om det: https://social.msdn.microsoft.com/Forums/en-US/86bcc99e-9dcf-452b-a31d-f1e1132ed8b0/create-an-xbox-test-account-not-working?forum=partnercenterapi
}
 
Verkar vara en bra länk:
  https://developer.microsoft.com/en-us/windows/support

Mer om hur man gör addons, informera användaren om att uppdateringar finns och annat smått o gott:
  https://docs.microsoft.com/en-us/windows/uwp/packaging/self-install-package-updates#download-and-install-package-updates-with-the-users-permission

{
  Lite analys av partner.microsoft.com's Analytics section: (https://docs.microsoft.com/en-us/windows/uwp/publish/acquisitions-report)
    Acquisition funnel
      345 personer har tittat på/laddat sidan för min app på microsoft store.
      13%, eller 45 personer har laddat ner den (fått en licens) till sin dator.
      62%, eller 28 av dessa har sedan installerat den. (Vilket bara betyder att många inte godkänner att pyttemjuk spionerar på vad de gör på sin dator. Säkert är detta nära 100% på riktigt)
      71%, eller 20 av dessa har sedan 'använt' appen. 
      <-För acquisitions-funnel ska man tolka siffrorna som hur många som 'överlever' processen att se appen i store till att använda den, och de har delat upp processen i de logiska steg som finns. (se den, ladda ner, installera, använda)
      Helt rätt ser det ut, det svåraste är att få folk att ladda ner en app. När de väl gjort det brukar man både installera och prova den. OBS: Jag vill veta mer om vad de menar med "använda" en app. OBSARE: Det ser man mer än väl under "Usage".
      100% verkar ha hittat den via microsoft store. 
        <-OBS: De kan se ifall användaren kommit till store via en extern länk och sedan laddat ner. Detta betyder faktiskt att 0% laddade ner appen via min hemsida, och indirekt via facebook. Så reklam-kampanjen på fejjan genererade 0 användare!!!
        (Detta backas upp av att de håller reda på en användare i 24 timmar, dvs. jag klickar på en extern länk, kollar in appen, och laddar sen ner den inom 24 timmar.)
      Ca. 20% har valt att varken ange kön eller ålder.
      Ca. 35% har valt att inte ange ålder, men anger kön.
      Så  45% har angett både ålder och kön.
      Men: 58% av användarna är 35 eller äldre. Helt klart en generations-app. 
    Usage (de senate 30 dagarna, idag är det 29/7)
      370 användare, varav 40 är nya under denna perioden.
      Men roughly 5 users är aktiva användare, så i princip är detta antalet personer som gillat appen hittills!!
      Cohort active usage:
        Antalet nya användare per vecka ligger kring 10. 
        Det är endast 1 eller 2 av dem som faktiskt behåller appen över tid.
        Så min överslagsberäkning på fem användare stämmer: kohortanalysen spänner över 9 veckor, och om man tittar på de mittersta 5 veckorna så är det 1 eller 2 'retainers' per vecka, så 7 användare har behållt appen.
      20 enheter/användare använder version 1.3.3.0, senaste. Det betyder två saker: 1. Auto update drar ner den till existerande användare, 2. nya användare. 
      Om jag filtrerar på 'Tablet' i device type ser jag att 1 person under 30 dagar använt appen. Resten är PC. Så skit i tablet, ingen vill ändå ha en skärmsläckare på en tablet. (jo! som bildvisare)
      
  Jag publicerade reklamkampanjen på facebook den 3/7, den ska godkännas först. Jag har en 10 euro kredit, så jag ska inte betala en krona för det:
  Use your €10 credit
  Your €10 credit will be applied to your ad account when you boost a post on this Page. Offer expires 4 Jul 2019, 23:40.
  <-Jag har ändrat annonsen till åldersgruppen 21-55, för 14-20 är 'likers' som bara klickar like på allt.
  <-23:11 den 5/7 ändrade jag till Usa, Europa, Canada, Australien och Japan, samt ålderkategorin 20-65+. Orsaken är främst att försöka få ner 'fake likes'.
    De här beskriver fenomenet exakt:
      https://www.businessinsider.com/facebook-advertising-fake-likes-2014-2?r=US&IR=T
    
    Jag skickade detta, säkert till helt fel plats eftersom det inte går att få tag på dem:
      Hi, I have 900+ likes from what looks like school kids from Indonesia for the most part. 
      I don't believe these kids would be interested in a screen saver!! So, they are fake likes.
      It destroys my commercial since it looks silly and obvious fake with 900 likes from kids.
      What can I do? 
      The link to the ad: https://www.facebook.com/madskullcreations/photos/a.2294037674171840/2294037584171849/?type=3&notif_id=1562296099624619&notif_t=page_post_reaction&ref=notif  
  
  Visar ens pågående annonskampanjer:
    https://www.facebook.com/adsmanager/manage/ads
  
  <-18:00 den 7/7 ändrade jag til desktop only.
    Hur man ställer in desktop only! :
      https://www.facebook.com/business/help/175741192481247?helpref=faq_content
  
  Jag la in facebook 'pixel' i element GoogleStats.ctp, och den verkar svara. Man ska kunna se nån form av statistik här senare:
    https://www.facebook.com/events_manager/pixel/settings?act=10151474039301406&selected_screen_section=DATA_SOURCES&pixel_id=394675634495135
    https://www.facebook.com/help/651294705016616
    
  Kampanjen avslutades den 13/7, eller redan den 11/7, efter 10 dagars körning. Slutsats: 10 klickar på länken, 4.492 'nådda' personer. 951 likes eller liknande. 
  För att dra ner excel-rapporter som faktiskt är vettiga:
    Gå till https://www.facebook.com/adsmanager
    Klicka på den svarta toppmenyn och välj Ads reporting under Measure & Report.
    Klicka i 'Day' under Time i menyn till vänster, sedan Country under Delivery.
    Klicka på knappen Export högst upp till höger ovanför resultatlistan.
    (Mer detaljerat här: https://www.facebook.com/business/help/229431170840352)
    
  Slutsatser: 
    För länder som är nåtsånär rika:
      1 visning kostar 0.01 euro
      1 klick på annonsen kostar 0.1 euro.
      ..Reach/Impressions är båda 1 för US och SE, men i US kostade den 0.01, i SE 0.00... Förklara den om du kan. :) 
      Så här!
        17 Reach/Impressions i Ghana (GH) kostade mig 0.00 euro. Det förklarar en del. Prissättningen varierar alltså VILT mellan olika länder!
        
Behöver ni hjälp med att sätta upp annonsering på facebook? Vi hjälper er!
  Vi sätter upp en annons med de bilder och den text ni ger oss. Alternativt hjälper vi er annonsera en existerande post på facebook. 
  Tillsammans väljer vi ut målgrupper för annonsen och/eller vilka områden såsom städer, kommuner eller länder som annonsen ska visas i.
  Målgrupper kan indelas i ålderskategorier, kön, intressen och många andra faktorer. Man kan också välja mellan vilka tider på dygnet en annons ska visas, samt mellan vilka datum annonsen ska vara aktiv. 
  Slutligen kan man också ställa in hur annonsen ska visas, ska den visas för så många som möjligt eller är det viktigt att så många som möjligt klickar på annonsen och gillar den eller kommenterar den. 
  En annons kan pausas och ändras under tiden den visas. 
  En annons kan också avbrytas varpå kvarstående insats kan återbetalas. Återbetalningen kan ta en viss tid.
  
  Om ni har en existerande sida på facebook så behöver ni tilldela mig rollen 'Advertiser'. Det gör man under sidans inställningar/settings Page roles. I det fallet sätter ni upp ett betalningsmedel för annonserna, vanligtvis ett kreditkort eller paypal. 

Kostnad för att sätta upp en annons:
  1500 kronor i arbetskostnad. (3h á 500 kronor)
  Insats för annonsen. 
  Insatsen betalas i förskott.
  14 dagars faktura på arbetskostnaden.
  
I arbetskostnaden ingår:
  Definiera annonsens målgrupper och områden den ska visas i, samt andra detaljer.
  Sätta upp annonsen och aktivera den.
  Ställa samman en rapport i excel i slutet av annonsperioden.
  
  Vill ni ha extra rapporter eller ändringar i annonsen under annonsperioden tar vi 450 kr i timmen.
  
  Här är de 10 bästa skärmsläckarna: :) 
    https://www.digitalcitizen.life/top-screen-savers-windows
    <-polar clock 3 !!!!!! Coolt, precis det jag viljat göra så länge!
  
  Nyckelord:
    https://www.wordstream.com/blog/ws/2012/11/14/how-to-rank-for-a-keyword
    
    screensaver
    yoss
    yoss screensaver   -Den här borde definitivt synas i resultaten på google, men gör det inte!
    your own screensaver
    code your own screensaver
    code yoss
    
    flashy javascript demos
    good screensavers
  
} 

  <-DONE: Kolla att appen publicerats och går att installera!
    <-Allt fungerar! Men jag glömde ändra versionsnr i about-boxen!
  <-DONE: Kolla att annonsen är ute och fungerar! Se skärmdumparna. :) 
    DONE: Fixa så skärmsläckaren klarar alla upplösningar (min skärm) och lägg upp. 
      <-DONE: Lägg upp en renskalad exempelkod också, som bara har en studsande boll. :) (Dr. Madskull gör det)

Ny submission (nr 4) version 1.3 ivägskickad 23/7 där jag snabbt tagit bort stöd för xbox igen, samt fått in stöd för att visa bilder i javascriptet.
  <-V 1.3.4.0 som appxpackage.
  <-Jag publicerade appen den 26/7 (natten till) samt återpublicerade så att folk kan ladda ner och hitta den igen.

Ny submission version 1.2 ivägskickad 18/7 med viktiga buggfixar, stöd för xbox, 7 olika skärmsläckare och förbättrat interface.
  <-Version 1.2.7.0 i appxpackages.
  <-Publicerades i store 22/7. Nu ska den vara för xbox med!
    <-Jag avpublicerade illa kvickt! Den krashar direkt och försöker starta om direkt, med en störande box som hela tiden dyker upp.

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

Pågående: Jag tänkte att om jag postar länkar till mina kodexempel lite här och var så gör jag indirekt reklam för skärmsläckaren. Här är sidor jag lagt upp länkar på:
  https://www.reddit.com/r/atwoodslaw/

{
  DONE: Slå på kontaktformuläret på forumet igen. 
  
  DONE: OBS! Du måste använda reklampengarna på facebook! Tisdag. Det är antalet användare som är viktigt att få upp nu. Steget därefter är att skriva ett betal-plugin med värdefulla funktioner.
  
  ONGOING: Skriva och ladda upp nya skärmsläckare! Om du skriver ihop flera en dag, nöj dig med att ladda upp en om dagen, så det är ett bra flöde på sajten.
  
  ONGOING: hashtags. Det finns inte i phpbb, vilket ju suger hästsko. En "workaround" är så klart vanliga sökningen, detta fungerar:
    [url=https://app.madskullcreations.com/forum/search.php?keywords=version1point3]#version1point3[/url]
    <-Kan den klara sig utan full jävla sökväg?!
    <-Det går inte med punkt, minus, underscore eller |, så det blev 'point'. Helt jävla värdelöst.
    <-Här har någon svarat med ett fint exempel där han använder jQuery (!) för att söka upp hashtags på sidan och länka dem till den vanliga sökfunktionen:
      https://www.phpbb.com/community/viewtopic.php?f=496&t=2338921
  
  TODO: Beskriv funktionsbiblioteket jsYossGeneral som låter dem ta index på hemkatalogen, skapa ett nytt forum Docs.
  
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
          Nope, de ville inte igen. Du får kontakta dem och påpeka att det gäller min subdomän app.madskullcreations.com, de vägrar ju godkänna en subdomän...
    OBS: Den ville inte acceptera subdomäner, ska bli intressant att se hur jag ska stoppa in reklam endast på
    app.madskullcreations.com...
    https://www.google.com/adsense/new/u/0/pub-8939899613488061/home
    Att lägga till en subdomän:
      https://support.google.com/adsense/answer/9130110?hl=en
    Att göra en xml sitemap:
      https://www.seo-guide.se/xml-sitemap
    Den här sätter poäng på en sajt:
      https://domainstats.com/madskullcreations.com
    
  
  DONE: ett minimalistiskt javascript som ritar ut bollar, full med dokumentation som förklarar lite av varje.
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
  
  DONE: Nu kan man sätta ett betyg på ett inlägg i forumet Uploads, femstjärnigt system. Plugin:
    /home/madskull/app.madskullcreations.com/forum/ext/thetopfew/ratekit/
  
  AVVAKTA: Paypal donate knapp och länkar ska innehålla användarens session id, och vid fullföljd betalning återkommer de till yoss_thankyou, som ska kunna få det i retur från paypal. 
  Sedan ska man kunna petta paypals api med detta och få ut användarens email.
    <-Appen kan också skicka med unikt id för användaren, på så vis kopplas allt rätt direkt. 
    <-Avvakta för de kan faktiskt klicka på donate på hemsidan lika gärna, och detta arbetet är rätt jädra stort!
}

DONE: länka lite. 
  https://www.facebook.com/madskullcreations
  Latest, most gruesome app ever released. Take a look: 

{
  Till version 1.4 !! 
        
  TODO: Det här är en klassiker som skärmsläckare:
    DONE: http://slicker.me/javascript/fire/fire.htm <-Uppladdad och urfin. :) 
    http://slicker.me/javascript/scroll.htm
  
  TODO: Kasta vidare undantag så att det ändå hamnar i windows store statistiken. 
  
  TODO: Få det att fungera på xbox! Se blocket högst upp i filen kring detta.
  Hur ser det ut på xbox?! Där finns det inget aktivitetsfält. Inga fönster heller.. Settings borde isåfall dyka upp ovanpå skärmsläckarens fullskärmsfönster. Eftersom appen antingen är på, dvs. fullskärm, eller av.
    <-Tja, nej. De verkar eftersträva endast spel, och jag har ju fått rätt på en del annat kring xbox, så du kanske ska ta och regga Tims och mitt spel istället? Och se hur långt det går att komma.
  
  TODO: Eftersom du inte ska ha köpe-addon nu, ta bort "Use your contacts" och kommentera bort klassen.
  ONGOING: Titta igen på ett addon, ett köpe. Det ska ju innehålla nåt vettigt också!
    NOTE: I samband med att du släpper addonet kan du erbjuda det gratis till existerande användare! "promotional code"
      https://docs.microsoft.com/en-us/windows/uwp/publish/send-push-notifications-to-your-apps-customers
      Du får en översikt om du klickar på Engage i partner-center. (utanför själva appens sidor, rakt under WINDOWS)
      
    Alla sådana här funktioner ligger i ett köpe-addon, 7 kronor. Sen släpper jag ett till med fler funktioner i.
    Ett köpe-addon fungerar helt enkelt så här: 
      1. De ligger med i koden från början!
      2. Vid startup kontrollerar den vilka addons som köpts in, och så sparas det ner i en variabel, true/false.
      3. När StartScreenSaverAtThisTime(kl) anropas, kollar den ifall addonet är inköpt. 
        a. Yep. Kör koden. 
        b. Nope. Flompa upp en dialogruta som säger att man måste köpa addon x, och returnera false. Den fortsätter köra, men kanske kraschar javascriptet. (mina kodexempel defaultar till nåt vettigt ifall man inte köpt addon x)
     <-Testa en köpplugin:
          jsYossPlugin.getDir() - Om man inte köpt addonet så dyker en dialogruta upp "You must buy the YossPlugin to use the getDir function!" 
     <-INNEHÅLL!!
        Översikt:
          https://docs.microsoft.com/en-us/uwp/api/
          
        acquire info about contacts:
          https://docs.microsoft.com/en-us/uwp/api/windows.applicationmodel.contacts
        access email, appointments, calendars, and so on:
          https://docs.microsoft.com/en-us/uwp/api/windows.applicationmodel.userdataaccounts
          
        https://docs.microsoft.com/en-us/uwp/api/Windows.Devices.Geolocation.Geolocator
        https://docs.microsoft.com/en-us/uwp/api/windows.services.maps
        https://docs.microsoft.com/en-us/uwp/api/windows.applicationmodel.contacts
          
        Whats the difference:
          https://docs.microsoft.com/en-us/uwp/api/windows.devices.power
          https://docs.microsoft.com/en-us/uwp/api/windows.system.power
        kamera och sådant intressant:
          https://docs.microsoft.com/en-us/uwp/api/windows.devices.perception
          
      

  ONGOING: Några fler funktioner som kan vara bra att ha i jsYossGeneral:
          DONE: hideControlBox(true) - Gömmer minimize och state-boxen så länge musen inte rör sig. Försvinner igen efter tre sekunders orörlighet. Om false visas den alltid, som vanligt. False är standard.
          <-hideControlBox();
          DONE: hideMouse(true) - Gömmer muspekaren när man inte rör den. Så fort man rör den så visas den igen, och försvinner efter tre sekunder.
          minimizeOnKeyboard(true) - Gör så att hela appen minimeras när man trycker ner en knapp på tangentbordet. Default är false.
          minimizeOnMouseMove(true) - Samma, så fort musen rör sig mer än x pixels minimeras skärmisen. Default är false.
          minimizeOnMouseClick(true) - Samma, höger/vänsterklick minimerar. Default false.
        
  TODO: En skärmsläckare borde kunna spara data i storage eller vad det heter. Cookies.
      
  TODO: Gör en video till store, det ser så mycket coolare ut.
  
  ONGOING: Det krashar clean på Tims dator, och flera andra verkar det som.
      FIXAT: yossSchemeHandler::Create() krashar ju med en exception!
        Den borde så klart ge användaren/kodaren HJÄLP istället för att DÖDA appen. :------|=
          <-Yep, nu anropar den ScreenSaver.ErrorInJavascript() med felmeddelandet istället, och så fortsätter appen fungera. :-)
      <-TODO: Låt Tim testa.

    <-NJA: Jag har en teori om att Program.FetchDocumentsPathAsync() helt enkelt inte har rättigheterna, och då krashar det tidigt. 
      DONE: Jag har nu lagt en try-catch kring _allt_ i startupen, och förbättrat output så att den även dumpar Data-arrayn i undantaget.
      
    <-FIXAT: Jag kom på en sak.. Iomed att jag fångar alla exceptions och sparar i en textfil, så rapporteras dessa 
      heller inte till microsofts flumbarer. Därmed får jag inget veta!
      <-Den borde helt enkelt kasta vidare undantaget..
        DONE: Meddela användaren och be denna maila mig fel-loggen.
          <-Det ploppar upp ett fönster vid krash med en textruta varifrån man kan kopiera innehållet enkelt och 
            en knapp som öppnar kontaktsidan.
      
  FIXED BUG: Could not find file 'C:\WINDOWS\SysWOW64\icon_paused.ico'.
    <-Den letar efter filjävelen där!! Varför?! Den finns ju i den lokala katalogen. Och den hittar ju de övriga filerna, som INTE HELLER finns i Sysvoff!! 
      <-Nej, den hittar inte de heller! Det är helt enkelt så att new Icon("slorf.ico") inte gör samma sak som 
        när ikonen är förvald..
        <-Fixen var att ange full sökväg.
      
  DONE: Testa att be getHomeDirectoryFiles() ladda bilder från slumpmässig katalog på datorn med, som användaren väljer. (Man kan välja javascript från vilken katalog som helst, inga problem, men tror inte javascriptet får lov att göra samma sak.)
  <-Jo, det är klart den får! Javascriptet skickar en sträng innehållandes en sökväg som c-sharp sedan använder för att ta dir på. c-sharp får göra allt, eftersom användaren gett sitt samtycke. "Uses all system resources".
      
  FIXAT: Kolla krasch-loggen: stackTrace.tsv i Downloads, från partnercenter, Analytics/Health.
    <-Jag körde först Load(url) och direkt efter Reload(true) så browsern måste känt sig lite trängd.
  
  DONE: Högerklicksmeny på ikonen nere i aktivitetsfältet. Då visas några val: Pause screensaver, Settings, Boot up screensaver, Quit. Vänsterklickar man kommer settings upp. 
  <-DONE: Pause screensaver är en 'sluta för helvete störa mig mitt i filmen!' inställning, som ersätter alla hemska försök att begripa hur man får ut data om hur mycket datorn används.
    <-DONE: Denna ska också finnas som ett "P" i fullskärm, så man snabbt kan pausa ihjäl skärmsläckaren. 
    <-DONE: Samt i settings, en enkel kryssbox "Pause screensaver".   
    <-DONE: Ikonen i aktivitetsfältet ska ha en liten pausad-ikon också.

  DONE: Got minimized meddelandet visas bara tre gånger, sen slutar den tjata.

  DONE: Settings-fönstret minns vilken flik som senast var aktiv mellan stängningarna.

  DONE: Under Select javascript knappen ska det finnas en (ljus)grön knapp "download more screensavers online"
    kanske på två rader med liten, vit text? 
    <-Blev snyggt med 3 bilder, vanlig, hover, mouse down. :) 
    
  FIXAT: Bugg i javascriptet; det pausar och så nu ju, men tiden har ändå gått sedan den minimerades. Då är plötsligt samtliga prickar uråldriga och överlever fint på sig själva! 
    <-Det vore verkligen synd att skeppa iväg detta! Fixen är så klart att spela in tiden scriptet varit pausat, det har vi redan löst en gång i tiden.
    <-Muu? Händer detta ens? Kolla lite siffror. I så fall vore det najs att dra av pausad tid, tror jag kodat det en gång. 
      <-Jo, det hände, det var ju därför the ancients blev så gamla på en gång när man haft den minimerad en stund.
  
  DONE: Fixat ikonerna i de olika formulären så det är samma ikon överallt.
    <-...suck. Det ändras korrekt i debug-läge, men installationspaketet visar ändå fel ikon. Måste vara nån vansinnig cache i windows.
}

{
  Till version 1.3 !! (Som är en panik-version för att det krashade på xbox)
    Detta är Submission nr 4.
  
  DONE: Ta bort xbox som plattform igen, tills allt är på plats kring det.
    
  DONE: Det funkar att ladda en eller flera bilder, som man vet filnamnet på.
    DONE: Men du måste ha en getHomeDirectoryFiles() för att kunna få bilder. I jsFileLoader, men döp om den till jsYossGeneral.
    DONE: Gör isåfall en skärmsläckare som laddar bilder i en klassisk filmvisare.
      
  DONE: Release-text med buggfixarna: 
    Now you can load images, yeah, actually any filetype into your javascript! The demo yoss_picture.js show you how. 
    Now it is possible to get directory content of your Documents/YourOwnScreenSaver folder! The demo yoss_slideshow.js show you how to do it!
}

{
  Till version 1.2 !!  
  
  DONE: Versionshantera i bitbucket för helsicke!
    <-https://bitbucket.org/Snorvarg/yoss/src/master/
    
  DONE: Starta inte skärmsläckaren (alltså dra inte igång fullskärm och skärmsläckaren, gå ej till States.Running) om användaren loggat ut eller låst datorn.
    <-Ligger i Program.cs, SystemEvents_SessionSwitch().
    <-Jag har frågat i forumet eftersom det ska vara så jävla svårt att ta reda på såna här grejer själv..
      https://social.msdn.microsoft.com/Forums/en-US/4944b061-5b3d-40c0-b259-e11581b7a46b/how-to-detect-when-user-login-or-logout?forum=wpdevelop
  
  DONE: Uppdatera versionsnumret i aboutrutan! Pallar inte: Se om du kan hämta numret från wapp.
    La till en yoss online! knapp också samt uppdaterade texten.
  
  DONE: Nya bilder i store. 
  
  DONE: Testa att publicera det till xbox, funkar det så funkar det!
    <-Det måste vara x64! Jag kompilerade ut en x86 och en x64 version, dvs. inte "Any CPU" som cefsharp ju inte klarar. 
      Antar att rätt version installeras på rätt enhet helt enkelt!
    <-NOTE: Om jag packar upp appxbundle filen så ser man att det finns två installationspaket: WappPackagingProject_1.2.7.0_x86.appx och WappPackagingProject_1.2.7.0_x64.appx, samt de olika skalorna som varsitt litet paket. 
      Man kan också se att installationspaketet blir precis dubbelt så stort. ;-) 

  DONE: Förbättrat ett flertal bilder för lägre upplösning, texten utgör en större andel av bilden. (JonsEgnaDyraImages)
  
  DONE: ScreenSaver.SetupUserFolder() ska kopiera samtliga .js filer och inte bara javascript.js, så att alla fina scripten kommer in i katalogen.
  
  LATER: Den listar de 5 första/senaste använda javascripten så man kan snabbvälja bland dem. Under listan ska knappen ... finnas där man väljer ett annat javascript. Om man väljer ett som redan finns i listan så är det samma sak som att snabbvälja det.
    <-JUST NU: Så har jag gjort en dropdown där man kan välja bland samtliga som finns i katalogen. 
        Den ska istället ta de fem första eller senaste använda och visa där. 
          <-Dessa fem får sparas ner i en kommaseparerad sträng i registret. Om listan är tom tar den de fem första bara.
            Den lägger senaste tillagda först i listan. Så åker den sista ut när det blir mer än fem.
        Knappen "Select javascript" ska då istället heta "Add..", vara lika hög (liten) som dropdownen och ligga höger om.
        LATER: En checkbox "Randomize screensaver" som slumpar mellan de fem. 
  <-Why: Jag kan inte riktigt se nyttan med det..! Det lät snyggt som bara den, men med krånglet att ha max fem så suger det. Och att ha samtliga filer i en dropdown blir fult så fort det är mer än typ 10 filer. Så jag gömmer skiten. 
  
  DONE: Minimize, THEN exit. När man stänger av skärmsläckaren tar det alltid lite tid att döda browsern. Snyggare att minimera och sedan döda den, då ser det ut som att den försvinner direkt.
  
  DONE: En file change event för aktivt javascript så man slipper ladda om det. 
    <-DONE: latest reload timer i smått text under namnet eller så.
    <-DONE: Den hänger med file rename också.
    <-DONE: Om man tar bort aktuellt javascript så defaultar den nu till standard javascript.
    
  ONGOING: Man kan titta på GPU-användningen. Om den är hög betyder det att video eller ett spel är igång.
    <-Se klass Win32_VideoController, som helt onödigt spottar ur sig massa data kring mina två grafikkort. Men inget om processoranvändning eller temperaturer..
      Möjligen är denna läsvärd:
        https://docs.microsoft.com/sv-se/windows/win32/cimwin32prov/win32-voltageprobe
  
  AVVAKTA: Donate-knapp som leder till paypal. Se kommentarer i sektionen för hemsida.
  
  DONE: Statistiken i windows store visar att 27 krascher pga denna exception har hänt de senaste 30 dagarna (1 juli nu)
    clr_exception_system.io.filenotfoundexception_clrsetup_missingassembly_cefsharp.core.dll_8007007e_your_own_screen_saver.exe!unknown
    <-Filtrerar man på "Package version" ser man att 1.1.6 inte har en enda krash. Det är 1.0.73 som krashat 93 gånger.
    https://partner.microsoft.com/en-us/dashboard/analytics/reports/apphealth/details?productId=9P9WSPB7JZQR&failureHash=d0364c43-bcff-95e7-7534-918f53dd32b8&viewSelected=l72h
    
    <-Detta verkar ha slutat hända de senaste 3 dagarna, den 8/7 idag. 
    <-Det finns en "Stack trace" som inte fungerade just när jag provade.

  DONE: Release-text med buggfixarna: 
    You get a total of 7 different screensavers to enjoy and tweak!
    The screensaver no longer starts in the background when computer is locked, or when the user has logged out.
    When you are editing the javascript file it automatically reloads the file as soon as you save your changes, so you no longer need to click the "Reload" button. 
    Support for Xbox, the installation package now contains both an x86 and an x64 version. 
    The settings dialogue got a better overview with a tabbed interface.
    Some minor fixes and tweaks.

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

Den här länken hade jag viljat hitta från början, då den beskriver hur man lägger till 'Windows' namespacet:
  (har ett exempel på location api, kunde vara kul att ha det i betaladdonet)
  https://blogs.windows.com/windowsdeveloper/2017/01/25/calling-windows-10-apis-desktop-application/
  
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
      I filen Fancy Screen Saver.csproj:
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
  <-OBS: Det var 'TrustedInstaller' som var ägare.
  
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
