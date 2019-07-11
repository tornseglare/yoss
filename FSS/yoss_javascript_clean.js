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
 *  This is a simplistic screen saver meant to get you started with the basics in place.
 * 
 */
  
// See Resize().
var ScreenWidth;
var ScreenHeight;

// It starts in paused mode, and gets activated by the focus event.
var screenSaverPaused = true;
    
// Canvas 2d surface, for drawing on.
var ctx = null;

// Time variables are good to have.
var Now = 0;
var Past = 0;
var ElapsedTime = 0;

var fancyMessage = "Hello there";

var r=0;
var g=0;
var b=0;
var x=0;
var y=0;
var radius=0;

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
    fancyMessage = "hidden";
  	EnterSomeKindOfPause();
  }
  else
  {
    fancyMessage = "not hidden";
  	ResumeFromSomeKindOfPause();
  }
}, false);
window.addEventListener('blur', function(){
  fancyMessage = "blurred";
  EnterSomeKindOfPause();
}, false);
window.addEventListener('focus', function(){
  fancyMessage = "focused";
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
    
  // Call at startup to get a good start time.
  ComputeTime();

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
    fancyMessage += " got paused!";
    return;
  }
  
  ComputeTime();

  Update();
  Draw(ctx);
  
  window.requestAnimationFrame(GameLoop);
}

// Compute ElapsedTime since last frame.
function ComputeTime()
{
  Past = Now;
  Now = (new Date()).getTime();
  ElapsedTime = Now - Past;
  
  // If there has been a long pause we just ignore it! Minimizing the app makes this happen.
  if (ElapsedTime >= 300)
  {
    Past = Now;
    ElapsedTime = 0;
  }
}

// Logic and Drawing is good to put in two different functions, it keeps it organized. But you might just do everything in the GameLoop().
function Update()
{
  r = Math.floor(Math.random() * 255);
  g = Math.floor(Math.random() * 255);
  b = Math.floor(Math.random() * 255);
  
  x = Math.floor(Math.random() * ScreenWidth);
  y = Math.floor(Math.random() * ScreenHeight);
  
  radius = Math.floor(Math.random() * 100);
}

// Draw everything.
function Draw(ctx)
{
  // Clear previous frame by drawing a black box. Turn this off to get interesting results.
  // ctx.fillStyle="black"; 
  
  // We clear 'slowly' with a semi-transparent black, so it clears out after a few frames.
  ctx.fillStyle = "rgba(0, 0, 0, 0.03)"; 
  ctx.fillRect(0,0,ScreenWidth,ScreenHeight);

  // save() and restore() are great to use in conjunction with translate(), rotate() and scale().
  ctx.save();
  {
    // Notepad++ supports closing braces, so I tend to surround blocks of code with them even 
    // when it is not codewise needed.
    
    // Draw stuff.
    
    ctx.beginPath();
    ctx.arc(x, y, radius, 0, 2 * Math.PI);
    ctx.fillStyle = "rgba(" + r + ", " + g + ", " + b + ", 1)"; 
    ctx.fill();
  }
  ctx.restore();

  // Enable this if you want debug output.
  // ctx.fillStyle="#fff";
  // ctx.font="25px Arial";
  // ctx.fillText(fancyMessage, 10, 10 + 25);
}
