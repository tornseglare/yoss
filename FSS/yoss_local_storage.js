// Strictly check for source code errors.
"use strict";
  
/**
 * This javascript has been designed to run with the app "Your Own Screen Saver". 
 * It is open source and free to use. Please leave these lines as a reference in code if you modify it. 
 * Programmer: Jon Lennryd 2020.
 * 
 * See more code examples at http://app.madskullcreations.com/yoss to get a better understanding about events and 
 * how to use the screen saver in different ways!
 *
 * What's this? 
 * 
 * This is a simple usage example on how to use the localstorage for saving and loading data on disc. 
 * 
 * You can examine the stored data in the folder \Documents\YourOwnScreenSaver\cache, which contains the browsers cache-structure. 
 * It can be deleted at any time, I guess it might be useful when you are debugging when using cookies and localstorage in your javascript.
 * 
 */
  
// See Resize().
var ScreenWidth;
var ScreenHeight;

// It starts in paused mode, and gets activated by the focus event.
var screenSaverPaused = true;
    
// Canvas 2d surface, for drawing on.
var ctx = null;

var Now = 0;
var LastDraw = 0;
var ElapsedTime = 0;

var fps = 5;
var fpsInterval = 1000 / fps; // milliseconds.

// Since localstorage is shared between any running javascripts, make sure you give your stash a unique name. A good habit is to give it the same name as your javascript file. 
var localStorageName = "yoss_local_storage";

// Will be loaded from localstorage.
var localStorageMsg = "nothing yet.";

// The onresize, visibilitychange, blur and focus events makes sure the javascript detects when the 
// screen saver app gets minimized and maximized. 
// 
window.onresize = function() {
  Resize();
};
document.addEventListener("visibilitychange", function() {
  // This happen when browser gets minimized.
  if(document.hidden)
  {
  	EnterSomeKindOfPause();
  }
  else
  {
  	ResumeFromSomeKindOfPause();
  }
}, false);
window.addEventListener('blur', function(){
  EnterSomeKindOfPause();
}, false);
window.addEventListener('focus', function(){
  ResumeFromSomeKindOfPause();
}, false);
 
// init() gets called as soon as the screen savers internal browser has loaded its page.
// The init() function is the only function you must have to make the screen saver work.
function init()
{
  // Resize the canvas so it fill up the entire screen.
  Resize();
    
  // Fetch the html element with the id 'canvas'. This is where all drawing takes place.
  var c=document.getElementById("canvas");
  ctx=c.getContext("2d");
  
  // Create a localStorage item which will persist reloading the javascript.
  if(typeof(Storage) !== "undefined")
  {
    if(localStorage.getItem(localStorageName) == null)
    {
      // Store the date of when this data was created.
      var now = new Date();
      localStorageMsg = "This javascript was run for the first time " + now;
      localStorage.setItem(localStorageName, localStorageMsg);
    }
    else
    {
      // Retrieve.
      localStorageMsg = localStorage.getItem(localStorageName);
    }
  }

  // Start the game loop!
  GameLoop();
}

function Resize()
{
  ScreenWidth = window.innerWidth;
  ScreenHeight = window.innerHeight;
    
  var cs = document.getElementById('canvas');		
  cs.height = ScreenHeight;
  cs.width = ScreenWidth;
}

function EnterSomeKindOfPause()
{
  // Loosing focus or getting hidden, meaning screen saver should pause.
  screenSaverPaused = true;
}
function ResumeFromSomeKindOfPause()
{
  // Regaining focus, meaning screen saver is back in full screen.
  screenSaverPaused = false;
  
  Now = Date.now();
  LastDraw = 0; // Make it draw first frame at once.
  
  GameLoop();
}

// The infurious loop
function GameLoop()
{
  if(screenSaverPaused)
  {
    // We got paused. Do not call requestAnimationFrame, just drop the loop until screen saver resumes.
    return;
  }

  Now = Date.now();
  ElapsedTime = Now - LastDraw;
  
  if (ElapsedTime >= fpsInterval)
  {
    // Enough time has passed, time to draw.
    LastDraw = Now;
    Draw();
  }
  
  // Always keep asking for the next animation frame.
  window.requestAnimationFrame(GameLoop);
}

var fontHeight = 28;
function Draw()
{
  ctx.fillStyle="black"; 
  ctx.fillRect(0,0,ScreenWidth,ScreenHeight);
  
  ctx.font= fontHeight + "px Arial";
  ctx.fillStyle ='rgb(255,255,255)';
  ctx.fillText("LocalStorage: " + localStorageMsg, 10,fontHeight); 

  var now = new Date();
  ctx.fillText("Current time: " + now, 10,fontHeight * 2); 
}
