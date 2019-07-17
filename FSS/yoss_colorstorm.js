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
 *  This demo is redrawing the canvas 10 times a second by just skipping the redrawing until enough time has passed. 
 *  This lower the cpu usage which can be good for a screen saver.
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

var Now = 0;
var LastDraw = 0;
var ElapsedTime = 0;

var fps = 15;
var fpsInterval = 1000 / fps; // milliseconds.

var hiddenCanvas = document.createElement('canvas');
var hiddenCtx = hiddenCanvas.getContext("2d");

var degrees = -10;
var dSpeed = 0.1;

var drawCounter = 0;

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
  var c = document.getElementById("canvas");
  c.style.backgroundColor = "#fff";

  ctx = c.getContext("2d");
  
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
  
  hiddenCanvas.height = ScreenHeight;
  hiddenCanvas.width = ScreenWidth;
  
  //console.log();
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
    // We got paused. Do not call requestAnimationFrame, just drop the loop until screen saver resumes.
    return;
  }

  Now = Date.now();
  ElapsedTime = Now - LastDraw;
  
  if (ElapsedTime >= fpsInterval)
  {
    // Enough time has passed, time to draw.
    LastDraw = Now;
    
    Draw(ctx);
  }
  
  // Always keep asking for the next animation frame.
  window.requestAnimationFrame(GameLoop);
}

// Draw everything.
function Draw(ctx)
{
  drawCounter++;
  
  degrees += dSpeed;
  if(degrees > 10)
  {
    dSpeed = -dSpeed;
    degrees = 10;
  }
  if(degrees < -10)
  {
    dSpeed = -dSpeed;
    degrees = -10;
  }
    
  var max = 255;
  r = Math.floor(Math.random() * max);
  g = Math.floor(Math.random() * max);
  b = Math.floor(Math.random() * max);
  
  // Copy the center rectangle, margins 10 px in from screen border. (meaning the copied picture is 20 px smaller on each side than original)
  var imgData = ctx.getImageData(0, 0, ScreenWidth, ScreenHeight);

  // hiddenCtx.fillStyle = "rgba(" + r + ", " + g + ", " + b + ", 1)"; 
  // var xRand = 20 - Math.floor(Math.random() * 10);
  // var yRand = 20 - Math.floor(Math.random() * 10);
  // hiddenCtx.fillRect(ScreenWidth / 2 + xRand, ScreenHeight / 2 + yRand, 2, 2);

  // Would be nice to be able to just use imgData directly with drawImage(), but it looks like we have to do it this way. 
  hiddenCtx.putImageData(imgData, 0, 0);
  // hiddenCtx.fillStyle = "#F00"; 
  // hiddenCtx.fillRect(10, 10, ScreenWidth - 20, 20);
  // hiddenCtx.fillRect(10, 10, 20, ScreenHeight-20);
  // hiddenCtx.fillRect(ScreenWidth - 40, 10, 20, ScreenHeight-20);
  // hiddenCtx.fillRect(10, ScreenHeight-40, ScreenWidth - 20, 20);
  
  // Stretch out the copied (smaller) image over the entire canvas.
  // Note! We are drawing the _canvas_ object, not its 2d context. 
  ctx.save();
  {
    // Let it go towards white.
    ctx.fillStyle = "rgba(255, 255, 255, 0.02)"; 
    ctx.fillRect(0,0,ScreenWidth,ScreenHeight);
    
    ctx.globalAlpha = 0.95;
    var speed = 0.02;  // Zoom-in speed.
    var xSide = ScreenWidth * speed;
    var ySide = ScreenHeight * speed;

    // Looks really nice but screen would need to be square, since it cuts at top and bottom on a wide screen.
    ctx.translate(ScreenWidth / 2, ScreenHeight / 2);
    ctx.rotate(degrees * Math.PI / 180);
    ctx.translate(-ScreenWidth / 2, -ScreenHeight / 2);
    
    ctx.drawImage(hiddenCanvas, xSide, ySide, ScreenWidth - xSide * 2, ScreenHeight - ySide * 2, 0, 0, ScreenWidth, ScreenHeight);
  }
  ctx.restore();

  // Now draw some particles in the center of the image.
  ctx.fillStyle = "rgba(" + r + ", " + g + ", " + b + ", 1)"; 
  for(var i=0; i<10; i++)
  {
    var max = 50;
    var xRand = max - Math.floor(Math.random() * (max));  // 0 to max
    var yRand = max - Math.floor(Math.random() * (max));
    xRand -= max / 2;
    yRand -= max / 2;
    
    var side = 2 + Math.floor(Math.random() * (10));
    
    ctx.fillRect(ScreenWidth / 2 - 1 - xRand, ScreenHeight / 2 - 1 - yRand, side, side);
  }
}
