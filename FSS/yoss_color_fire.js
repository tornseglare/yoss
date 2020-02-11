// Strictly check for source code errors.
"use strict";
  
/**
 * This javascript has been designed to run with the app "Your Own Screen Saver". 
 * It is open source and free to use. Please leave these lines as a reference in code if you modify it. 
 * Programmer: Jon Lennryd 2019.
 * 
 * See more code examples at http://app.madskullcreations.com/forum 
 *
 * What's this? 
 *  This is another age-old effect from the 90s; a fire!
 *  It is a two-dimensional array and the loop fetches the values from the rows below, smooth them out and draw the 
 *  result as red rectangles. The effect is a burning fire where the flames fade as they rise.
 *  
 *  I was inspired by this code example: (Here is also a nice visual explanation of how it picks its values)
 *    http://slicker.me/javascript/fire/fire.htm
 * 
 *  Variables to change to get you started:
 *    You can change the widht and height, which is the number of columns and rows in the fire. 
 *    Change the diminishFactor, it affects how quickly the fire fade out.
 *    The multiplier makes the entire fire go darker or brighter.
 *    Try to set the startAt to 0 to see the first ugly randomized row.
 *    Changing the frame rate (fps) only affects the speed of the fire rising. (and the cpu-usage of course)
 * 
 *  Around line 180 you can enable and disable the different parts to see different smoky color shows.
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

var fps = 20;
var fpsInterval = 1000 / fps; // milliseconds.
var currentFps = 0; // just for seeing the actual fps.
var averageFps = fps; // 

const height=60;    // number of rows
const width=80;    // number of columns
const diminishFactor = 4.04; // division to lower the value as the fire rises.
const multiplier = 0.7;//1.0; // Make the fire go brighter with a higher value here.
const startAt = 5; // Skip the lowest rows where the ugly randomness shows.

var fireArray;
var boxWidth;
var boxHeight;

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
  // Fetch the html element with the id 'canvas'. This is where we will do all drawing.
  var c=document.getElementById("canvas");
  ctx=c.getContext("2d");

  // Resize the canvas so it fill up the entire screen.
  Resize();
  
  initFireArray();
  
  // Start the game loop!
  GameLoop();
}

// Create an array of arrays. This way we can fetch a single value this way: var force = fireArray[x][y];
function initFireArray()
{
  fireArray = new Array(width);
  for(var x=0;x<width;x++)
  {
    fireArray[x] = new Array(height);
    for(var y=0;y<height;y++)
    {
      fireArray[x][y] = {r:0, g:0, b:0};
    }
  }
}

function Resize()
{
  ScreenWidth = window.innerWidth;
  ScreenHeight = window.innerHeight;
    
  var cs = document.getElementById('canvas');		
  cs.height = ScreenHeight;
  cs.width = ScreenWidth;
  
  boxWidth = ScreenWidth / width;
  boxHeight = ScreenHeight / (height - startAt);
  
  ctx.fillRect(0,0,ScreenWidth,ScreenHeight);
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

    currentFps = Math.round(1000 / ElapsedTime);
    
    // The average for the last 10 frames, to get a more stable number if framerate is high.
    averageFps *= 0.9;
    averageFps += currentFps * 0.1;
    
    Draw(ctx);
  }
  
  // Always keep asking for the next animation frame.
  window.requestAnimationFrame(GameLoop);
}

// Draw everything.
function Draw(ctx)
{  
  // randomize the first row at the bottom
  for(var i=0; i<width; i++)
  {
    // These three give a total randomness among the colors.
    // {
      // fireArray[i][0].r=Math.floor(Math.random()*256); // Using floor means it never reach 256. 
      // fireArray[i][0].g=Math.floor(Math.random()*256);
      // fireArray[i][0].b=Math.floor(Math.random()*256);
    // }
    
    // Orange is the new red.
    // {
      // fireArray[i][0].r=Math.floor(Math.random()*256); // Using floor means it never reach 256. 

      // // To get pitch dark areas. 
      // if(fireArray[i][0].r < 150)
        // fireArray[i][0].r = 0;
      
      // fireArray[i][0].g=Math.floor(Math.random()*fireArray[i][0].r);
      // fireArray[i][0].b=0;
    // }
    
    // 'Original' red fire screen saver.
    // {
      // fireArray[i][0].r=Math.floor(Math.random()*256);
      // fireArray[i][0].g=0;
      // fireArray[i][0].b=0;
    // }
    
    // Blue spooky blue.
    {
      fireArray[i][0].r=0;
      fireArray[i][0].b=Math.floor(Math.random()*256);

      // To get pitch dark areas. 
      if(fireArray[i][0].b < 150)
        fireArray[i][0].b = 0;

      fireArray[i][0].g=Math.floor(Math.random()*fireArray[i][0].b);
    }
  }

  // Note we are starting from the top, computing the fire-power with the values from the neighbours below.
  for(var y=height-1; y>0; y--) // every row
  {
    for(var x=0; x<width; x++) // every column
    {
      // Fetch the cell values from the neighbours below.
      var bl = FetchValue(x-1, y-1);
      var b = FetchValue(x, y-1);
      var br = FetchValue(x+1, y-1);
      var bb = FetchValue(x, y-2);

      // division to lower the value as the fire rises.
      fireArray[x][y].r=(bl.r+b.r+br.r+bb.r)/diminishFactor;
      fireArray[x][y].g=(bl.g+b.g+br.g+bb.g)/diminishFactor;
      fireArray[x][y].b=(bl.b+b.b+br.b+bb.b)/diminishFactor;
      
      if(y >= startAt)
      {
        // Draw the box.
        ctx.beginPath();
        ctx.rect(x*boxWidth, ((height - startAt - 1) - (y - startAt))*boxHeight, boxWidth, boxHeight);
        ctx.fillStyle ='rgb(' + fireArray[x][y].r * multiplier + ',' + fireArray[x][y].g * multiplier + ',' + fireArray[x][y].b * multiplier + ')'; // the red component of the RGB color is the value of the cell.
        ctx.fill();
      }
    }
  }
  
  console.log(fireArray[0][height-1]);
}

function FetchValue(x, y)
{
  // Wrap around to get a nicer look.
  if(x < 0)
    x = width - x;
  if(x >= width)
    x = x - width;
  
  if(y < 0 || y >= height)
    return {r:0,g:0,b:0};
 
  return fireArray[x][y];
}
