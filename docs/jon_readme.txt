
Dokument-struktur:
  Den här filen innehåller pågående version/release/submission. 
    Varje submission får ett litet block nedan. 
    ..samt lite översiktlig information, 'pågående' inlägg i forum, etc.
  submissionx.y.txt är releaser som gjorts. 
  initial_work.txt - Hur jag fick iväg första releasen!

Forumets användare:
  E:\Use\Hemsidor\app.madskullcreations.com\phpBB3_forum.txt

Den här länken är jättehemlig: (mina submissions är här)
  https://partner.microsoft.com/en-us/dashboard/windows/overview
  
Microsofts forum:
  https://social.msdn.microsoft.com/Forums/en-US/home
 
cefsharp har en del hemliga inställningar, varav vissa kan vara fråga om liv eller död: :)
 https://peter.sh/experiments/chromium-command-line-switches/#allow-running-insecure-content
 http://cefsharp.github.io/api/67.0.0/html/T_CefSharp_WinForms_CefSettings.htm
 OBS: http://cefsharp.github.io/api/67.0.0/html/P_CefSharp_AbstractCefSettings_JavascriptFlags.htm
 
NU: Fråga: "Jag har fyllt i rutan men det syns inte" Svar: "Fyll i rutan så syns det." FFS!! https://social.msdn.microsoft.com/Forums/en-US/e1f42109-6ba9-4278-995e-fca8b79e36c6/publishing-update-to-app-whats-new-is-not-shown?forum=partnercenterapi 
Jag ställde om frågan här, omformulerad:
https://social.msdn.microsoft.com/Forums/en-US/72323b6a-7deb-4366-9de0-02eb9570ed77/this-calling-device-type-is-not-allowed-to-perform-the-operation?forum=partnercenterapi
 
Verkar vara en bra länk:
  https://developer.microsoft.com/en-us/windows/support

Mer om hur man gör addons, informera användaren om att uppdateringar finns och annat smått o gott:  
  https://docs.microsoft.com/en-us/windows/uwp/packaging/self-install-package-updates#download-and-install-package-updates-with-the-users-permission

{
  Submission 5, version 1.4 ivägskickad 28/8 med viktiga buggfixar, publicerad samma dag! De e snabba ibland. :) 
    <-V 1.4.7.0 som appxpackage.
    <-Testad på virtuella windows 10 med, och det funkar där.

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
}
 
Pågående: Jag tänkte att om jag postar länkar till mina kodexempel lite här och var så gör jag indirekt reklam för skärmsläckaren. Här är sidor jag lagt upp länkar på:
  https://www.reddit.com/r/atwoodslaw/
  https://www.linkedin.com/feed/
  https://www.facebook.com/madskullcreations/
  https://www.electromaker.io/blog/article/cut-your-grass-with-a-diy-robot-lawn-mower-48

DONE: länka lite. 
  https://www.facebook.com/madskullcreations
  Latest, most gruesome app ever released. Take a look: 

Du kan väl göra ett 3D-demo i skärmsläckaren? 
  https://codepen.io/maximforever/pen/abbdQOE?editors=1010

{
  ONGOING: Skriva och ladda upp nya skärmsläckare! Om du skriver ihop flera en dag, nöj dig med att ladda upp en om dagen, så det är ett bra flöde på sajten.
    DONE: Ladda upp yoss_winterstorm. :) 
    DONE: Snöstorm! Från amigan, den tar föregående frame och zoomar in den, och ritar ut några nya pixlar i mitten.
    TODO: Ants! De har en hemruta, och så rör de sig utåt i olika riktningar, ändrar sig ibland. När de hittar käk tar de upp det, och lämnar ett spår efter sig. Varje ruta får en timestamp och en inital luktstyrka. På det viset kan de veta vilken riktning spåret går åt eftersom det blir svagare ju närmre maten det är. De får söka av de 8 grannarna och välja den med svagast styrka. Lukten avtar rätt snabbt, så ett spår som inte förnyas kontinuerligt försvinner fort.
}

{
  BUGG: om nåt blir 'färdigt' bakom skärmsläckaren, så förlorar den fokus, men förblir högst upp på skärmen. 
    <-Då pausar javascriptet. Synd.
    <-Alt+F4 stänger programmet som ligger i bakgrunden, ifall det försökt få fokus. (skärmsläckaren har tappat fokus)
    
  BUGG: chromium ligger gärna kvar och skräpar.. om det är skärmsläckaren eller wikipediaätaren vet jag inte. De går inte heller att avsluta..
    <-Kolla så det inte är wikiätarn, det är äldre kod så den kan vara den skyldige. 
    
  BUGG: Alt+F4 stänger skärmsläckaren utan att fråga.. 

  Skärmsläckaren hade startat när jag loggade in efter en omstart, så det är något i logiken där som inte fungerar.
    <-Ne, det är 'rätt', för den måste anta att den startas från startmenyn. Det blir rätt så fort man loggar in, för sedan upptäcker den korrekt att man låser datorn. (Tvärtom hade vart värre, då hade den inte startat ifall man startade från startmenyn.)

}

{
  Till version 1.5 !! 

  NU: De flesta krashar som händer är denna: "clr_exception_system.io.filenotfoundexception_clrsetup_missingassembly_cefsharp.core.dll"
    https://github.com/cefsharp/CefSharp/wiki/Frequently-asked-questions#Runtime_dependencies
    DONE: Jmfr listan med filer som måste vara med: https://github.com/cefsharp/CefSharp/wiki/Output-files-description-table-(Redistribution)
    
    Enligt docs:
    Cefsharp 65.0.0 and above	-> VC++ v2015, .NET	v4.5.2
      <-TODO: Så i princip ska du ta med de redistributable packages som microsoft har, läs här:
        https://docs.microsoft.com/en-us/cpp/windows/redistributing-visual-cpp-files?view=vs-2019
        TODO: Testa installationen på en ren windows emulering sen.
          <-Windows Sandbox är ren och enkel, men tyvärr fungerar inte Windows Store där. 
  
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
        minimizeOnKeyboard(true) - Gör så att hela appen minimeras när man trycker ner en knapp på tangentbordet. Default är false.
          <-Den här har en global keyboard hook som jag tänker att jag borde ta, för att få full kontroll över vad fan som skrivs även om appen e minimerad. >:) 
            https://stackoverflow.com/questions/35749505/how-to-implement-keyboard-handler-cefsharp-for-shortcut-keys
        minimizeOnMouseMove(true) - Samma, så fort musen rör sig mer än x pixels minimeras skärmisen. Default är false.
        minimizeOnMouseClick(true) - Samma, höger/vänsterklick minimerar. Default false.
 
  TODO: En skärmsläckare borde kunna spara data i storage eller vad det heter. Cookies.
      
  ONGOING: Gör en video till store, det ser så mycket coolare ut.
    <-FIXAT: Den måste vara 1920x1080 !! 
      https://www.onlineconverter.com
        <-Skalar upp fint!
    NU: Frågade på forumet varför det inte går att ladda upp en video:
      https://social.msdn.microsoft.com/Forums/en-US/dbae2a99-08e4-4070-880c-7a9e53af971c/cannot-upload-trailer-for-my-app-submission?forum=partnercenterapi
        
    docs:
      https://docs.microsoft.com/sv-se/windows/uwp/publish/app-screenshots-and-images#trailers 

  DONE: Dokumentation av jsYossGeneral:
    http://app.madskullcreations.com/forum/viewtopic.php?f=4&t=24&sid=822da603bc8f391a8ded08e20cb0ff0c
     
  DONE: Pause av skärmsläckaren ska stänga av sig efter 12 timmar.

  FIXAT: ExceptionHandler.StoreExceptionMessage() skrev ständigt över filen, den appendade inte! Nu gör den.
  
  DONE: Välkomstskärmen har en Close knapp, som stänger skärmen, och minimerar skärmsläckaren. Ny användare undrar nog var fan den tar vägen. Så det där windows-meddelandet i nedre högra hörnet ska dyka opp då.

  DONE: Kasta vidare undantag så att det ändå hamnar i windows store statistiken. 
    <-Ja, gör det, för jag tror att jag inte får all statistik längre. 
  
  NOFIX: Den uppdaterar inte standardjavascripten ifall de redan finns, och det gör de ju, när någon uppdaterar. Lite trist, användaren blir tvungen att ladda ner dem själv, eller inse att det räcker med att radera filen för att den ska återskapas. :) 
    <-Det finns inte riktigt nåt att göra åt det, för det blir svårt/omöjligt att kolla att användaren inte modifierat filen. Då skulle jag behöva samtliga versioner av filen och jämföra med användarens version..
    
  NOPE: Få det att fungera på xbox! Se blocket högst upp i filen kring detta.
  Hur ser det ut på xbox?! Där finns det inget aktivitetsfält. Inga fönster heller.. Settings borde isåfall dyka upp ovanpå skärmsläckarens fullskärmsfönster. Eftersom appen antingen är på, dvs. fullskärm, eller av.
    <-Tja, nej. De verkar eftersträva endast spel, och jag har ju fått rätt på en del annat kring xbox, så du kanske ska ta och regga Tims och mitt spel istället? Och se hur långt det går att komma.
    <-OBS: Jag reggade gambolchick som ett spel! Fortsätt och testa spelet på xboxen!! Se eget projekt under gambolchick.      
}


DONE: Länkar som funkar: (nåtsånär)
  https://app.madskullcreations.com/yoss
  https://app.madskullcreations.com/yoss_download_app
  https://app.madskullcreations.com/yoss_download_templates
  https://app.madskullcreations.com/yoss_upload_template
  https://app.madskullcreations.com/contact
  https://app.madskullcreations.com/yoss_privacy_policy
