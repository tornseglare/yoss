// Strictly check for source code errors.
"use strict";
  
/**
 * This javascript has been adapted to run with the app "Your Own Screen Saver". 
 * It is open source and free to use. Please leave these lines as a reference in code if you modify it. 
 * 
 * Original source: http://cssdeck.com/labs/full/fibrous
 * The awesome github-project awesome-canvas: https://github.com/raphamorim/awesome-canvas
 * 
  * See more code examples at http://app.madskullcreations.com/yoss to get a better understanding about events and how to use the screen saver in different ways!
 *
 * What's this? 
 *  This is a "fibrous" texture creator, looks like a rocky surface, a textile or a wrinkled paper. Just plain cool. 
 *  Code is copied from the awesome github-project "awesome-canvas" and adapted to yoss.
 * 
 */
  
// See Resize().
var ScreenWidth;
var ScreenHeight;

// It starts in paused mode, and gets activated by the focus event.
var screenSaverPaused = true;
    
// Canvas 2d surface, for drawing on.
var ctx = null;

// Time variables used to control the framerate.
var Now = 0;
var LastDraw = 0;
var ElapsedTime = 0;

// Limit the framerate, since 60fps will easily eat 100% of the processor. (mine at least.)
var fps = 30;
var fpsInterval = 1000 / fps; // milliseconds.

// Color of the lines are randomized at regular intervals.
var r=255;
var g=255;
var b=255;

// Setting this to a low value of 2-5 makes for a high altitude landscape view. 30 and higher creates a scratched metal surface.
var fuzzAmount = 10;
var layersDrawn = 0;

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

  Now = Date.now();
  LastDraw = 0; // Make it draw first frame at once.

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
  
  GameLoop();
}

// The infurious loop
function GameLoop()
{
  if(screenSaverPaused)
  {
    // Do not call requestAnimationFrame, just drop the loop until screen saver resumes.
    return;
  }
  
  Now = Date.now();
  ElapsedTime = Now - LastDraw;

  if (ElapsedTime >= fpsInterval)
  {
    // Enough time has passed, time to draw.
    LastDraw = Now;

    var _i;
    var rounds =  40;
    
    // ctx.fillStyle = "rgba(0, 0, 0, 0.01)"; 
    // ctx.fillRect(0,0,window.innerWidth,window.innerHeight);  
    
    for (_i = 0; _i <= rounds; _i++) {
      drawLayer(Math.random() * ScreenHeight);
      
      // Change line color after a while to let the stone/surface get tainted.
      if (layersDrawn % (rounds * 60) == 0) {
        var min = 32;
        var max = 255 - min;
        r = min + Math.floor(Math.random() * max);
        g = min + Math.floor(Math.random() * max);
        b = min + Math.floor(Math.random() * max);
      }
    }
  }
    
  window.requestAnimationFrame(GameLoop);
}

// It is drawing a line from left to right, jumping up and down. Lots of these create pretty impressive surfaces.
function drawLayer(startY) 
{
  var lastX, lastY;
  layersDrawn++;
  lastY = startY || ScreenHeight / 2;
  lastX = 0;
  
  // ctx.strokeStyle = "rgba(" + r + ", " + g + ", " + b + ", 1)"; 
  
  if (Math.floor(layersDrawn / 10000) % 2) {
    ctx.strokeStyle = "rgba(" + r + ", " + g + ", " + b + ", 0.05)"; 
  } else {
    ctx.strokeStyle = 'rgba(0, 0, 0, 0.05)';
  }
  
  ctx.beginPath();
  ctx.moveTo(lastX, lastY);
  
  while (lastX < ScreenWidth) {
    lastX += 10;
    lastY += fuzz();
    ctx.lineTo(lastX, lastY);
  }
  
  ctx.lineTo(ScreenWidth, 0);
  ctx.lineTo(0, 0);
  ctx.closePath();
  ctx.stroke();
}

// Returns a floating number between -fuzzAmount and fuzzAmount. (-10 to 10)
function fuzz() {
  if (Math.random() < 0.5) {
    return Math.random() * fuzzAmount;
  } else {
    return Math.random() * fuzzAmount * -1;
  }
}

