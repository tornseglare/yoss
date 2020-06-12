
Dokument-struktur:
  Varje submission hamnar i en egen fil submissionx.y.txt.
    Den senaste/högsta versionen är pågående version!
  Den här filen innehåller lite översiktlig information, 'pågående' inlägg i forum, etc.
    Innehåller även submissions till microsoft store, datum etc.
  initial_work.txt - Hur jag fick iväg första releasen!

OBS: Alla nuvarande kommentarer om vad som pågår finns i submission1.5.txt ! 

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
    <-OBS: Se eventet ScreenSaver_Deactivate() där du kör this.Activate(); för att återfå fokus. Fungerar inte det? 
      <-Vilken app var det som blev 'färdig' ?? Svårt att testa nu ju..
    
  BUGG: chromium ligger gärna kvar och skräpar.. om det är skärmsläckaren eller wikipediaätaren vet jag inte. De går inte heller att avsluta..
    <-Kolla så det inte är wikiätarn, det är äldre kod så den kan vara den skyldige. 
    
  BUGG: Alt+F4 stänger skärmsläckaren utan att fråga.. 

  Skärmsläckaren hade startat när jag loggade in efter en omstart, så det är något i logiken där som inte fungerar.
    <-Ne, det är 'rätt', för den måste anta att den startas från startmenyn. Det blir rätt så fort man loggar in, för sedan upptäcker den korrekt att man låser datorn. (Tvärtom hade vart värre, då hade den inte startat ifall man startade från startmenyn.)
}


DONE: Länkar som funkar: (nåtsånär)
  https://app.madskullcreations.com/yoss
  https://app.madskullcreations.com/yoss_download_app
  https://app.madskullcreations.com/yoss_download_templates
  https://app.madskullcreations.com/yoss_upload_template
  https://app.madskullcreations.com/contact
  https://app.madskullcreations.com/yoss_privacy_policy
