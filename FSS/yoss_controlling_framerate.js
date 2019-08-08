// Strictly check for source code errors.
"use strict";
  
/**
 * This javascript has been designed to run with the app "Your Own Screen Saver". 
 * It is open source and free to use. Please leave these lines as a reference in code if you modify it. 
 * Programmer: Jon Lennryd 2019.
 * 
  * See more code examples at http://app.madskullcreations.com/yoss to get a better understanding about events and how to use the screen saver in different ways!
 *
 * What's this? 
 *  This is an example of how to control the framerate. Normally the browser tries to call your drawing function when it is ready for updating 
 *  the display. It tries to maintain this at 60 fps. 
 *  This demo is redrawing the canvas 3 times a second by just skipping the redrawing until enough time has passed. 
 *  This lower the cpu usage which can be good for a screen saver.
 *  
 *  The total pause time and total run time are not part of the framerate-control, but keeps track of how long the javascript 
 *  has been actively running, and how long time it has been paused. This can have any number of uses.
 * 
 * https://stackoverflow.com/questions/19764018/controlling-fps-with-requestanimationframe
 * 
 */
  
// See Resize().
var ScreenWidth;
var ScreenHeight;

// It starts in paused mode, and gets activated by the focus event.
var screenSaverPaused = true;
    
// Canvas 2d surface, for drawing on.
var ctx = null;

var r=0;
var g=0;
var b=0;
var x=0;
var y=0;
var radius=0;

var Now = 0;
var LastDraw = 0;
var ElapsedTime = 0;    // Since last draw.

var jsStartTime = 0;    // Time when the javascript started.
var TotalPauseTime=0;   // Recording the total time javascript has been paused.
var EnterPauseTime = 0;
var TotalRunTime = 0;   // Total active run time. (time since start of javascript minus time javascript has been paused.)

var fps = 3;
var fpsInterval = 1000 / fps; // milliseconds.
var currentFps = 0; // just for seeing the actual fps.
var averageFps = fps; // 

var numCirclesPerFrame = 1; 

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

// Called as soon as the page has loaded. This happens from the screen saver app.
// The init() function is the only function you need to have to make the screen saver work.
function init()
{
  // Resize the canvas so it fill up the entire screen.
  Resize();
    
  // Fetch the html element with the id 'canvas'. This is where we will do all drawing.
  var c=document.getElementById("canvas");
  ctx=c.getContext("2d");
  
  jsStartTime = Date.now();
  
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
  
  EnterPauseTime = Date.now();
}
function ResumeFromSomeKindOfPause()
{
  // Regaining focus, meaning screen saver is back in full screen.
  screenSaverPaused = false;
  
  Now = Date.now();
  LastDraw = 0; // Make it draw first frame at once.
  
  if(EnterPauseTime != 0)
  {
    TotalPauseTime += Now - EnterPauseTime;
  }
  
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
  
  TotalRunTime = Now - jsStartTime - TotalPauseTime;
  
  if (ElapsedTime >= fpsInterval)
  {
    // Enough time has passed, time to draw.
    LastDraw = Now;

    currentFps = Math.round(1000 / ElapsedTime);
    
    // The average for the last 10 frames, to get a more stable number if framerate is high.
    averageFps *= 0.9;
    averageFps += currentFps * 0.1;
    
    Draw(ctx);
  }
  
  // Always keep asking for the next animation frame.
  window.requestAnimationFrame(GameLoop);
}

function Update()
{
  var max = 255;
  r = Math.floor(Math.random() * max);
  g = Math.floor(Math.random() * max);
  b = Math.floor(Math.random() * max);
  
  x = Math.floor(Math.random() * ScreenWidth);
  y = Math.floor(Math.random() * ScreenHeight);
  
  radius = Math.floor(Math.random() * 100);
}

// Draw everything.
function Draw(ctx)
{  
  // We clear 'slowly' with a semi-transparent black, so it clears out after a few frames.
  ctx.fillStyle = "rgba(2, 3, 2, 0.01)"; 
  ctx.fillRect(0,0,ScreenWidth,ScreenHeight);

  for(var i=0; i<numCirclesPerFrame; i++)
  {
    Update();
    
    // save() and restore() are great to use in conjunction with translate(), rotate() and scale().
    ctx.save();
    {
      // Notepad++ supports closing braces, so I tend to surround blocks of code with them even 
      // when it is not codewise needed.

      ctx.shadowBlur = 60;
      ctx.shadowColor = "rgba(" + r + ", " + g + ", " + b + ", 1)"; 
      
      ctx.beginPath();
      ctx.arc(x, y, radius, 0, 2 * Math.PI);
      
      // Make the color go towards grey by doing an average.
      var d = 8;
      ctx.fillStyle = "rgba(" + (r+r+g+b)/d + ", " + (r+g+g+b)/d + ", " + (r+g+b+b)/d + ", 1)";
      ctx.fill();
    }
    ctx.restore();
    
    ctx.fillStyle="#000";
    ctx.fillRect(0,0,ScreenWidth / 2,40);
    ctx.fillStyle="#fff";
    ctx.font="25px Arial";
    ctx.fillText(
      "FPS: " + currentFps + 
      " (" + Math.round(averageFps) + ") " + 
      "TotalPauseTime: " + Math.round(TotalPauseTime / 1000) + ", " + 
      "TotalRunTime: " + Math.round(TotalRunTime / 1000), 
      10, 
      10 + 25);
  }
}
