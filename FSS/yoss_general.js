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
 * This is a complete usage example of the jsYossGeneral functions library.
 * Examples found in the code:
 *  // Hide the boring control box in the lower left corner when mouse is not moving.
 *  jsYossGeneral.hideControlBox(true);
 * 
 *  // Hide the mouse when it is not moving.
 *  jsYossGeneral.hideMouse(true);
 * 
 *  // Move the mouse more than 32 pixels 'at once' and the screen saver minimizes. Call with -1 to disable minimize on mouse move.
 *  jsYossGeneral.minimizeOnMouseMove(32);
 * 
 *  // If you press any button, minimize the screen saver.
 *  jsYossGeneral.minimizeOnKeyboard(true);
 * 
 *  // Minimize screen saver from your code. It pops up the given message in the windows ballon tip title. Please note that when the screen saver gets minimized the javascript also gets paused, so there is no way for your script to forcefully regain control once minimized.
 *  jsYossGeneral.hideScreenSaver("I rest my case.");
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

var fps = 25;
var fpsInterval = 1000 / fps; // milliseconds.
var currentFps = 0; // just for seeing the actual fps.
var averageFps = fps; // 

var oneDegree = Math.PI / 180;

var map;
var mapHeight = 30; // The map are made up of tiles, this is the number of tiles in y.
var mapWidth = 50;
var boxWidth;       // The width and height of a tile, in pixels.
var boxHeight;

var buildings = new Array();   // All buildings reside in this array, as well as on the map.

var sunpowerGiveAway = 0.1;   // The spread to a squares immediate left and right.
var sunpowerDiminish = 0.95;  // While going down through the atmosphere, sun is diminishing.
var elmTransparency = 0.1;    // An obstacle is not very transparent.
var randomizeElements = false; // Set to false to turn of the random elements.
var probability = 0.7;        // probability of creating/clearing elements each frame.
var showData = false;         // Set to true to write out data in each square.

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
window.addEventListener("mousedown", function(event){
  if(event.button == 2)
  {
    // Minimize screen saver on right mouse click.
    jsYossGeneral.hideScreenSaver("I rest my case.");
  }
  else
  {
    MouseClicked(event);
  }  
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
  
  CreateMap();
    
  // Hide the boring control box in the lower left corner when mouse is not moving.
  jsYossGeneral.hideControlBox(true);

  // Hide the mouse when it is not moving.
  jsYossGeneral.hideMouse(true);

  // Move the mouse more than 32 pixels 'at once' and the screen saver minimizes.
  jsYossGeneral.minimizeOnMouseMove(32);

  // If you press any button, minimize the screen saver.
  jsYossGeneral.minimizeOnKeyboard(true);
    
  // Start the game loop!
  GameLoop();
}

var lsMsg = "";

function Resize()
{
  ScreenWidth = window.innerWidth;
  ScreenHeight = window.innerHeight;
    
  var cs = document.getElementById('canvas');		
  cs.height = ScreenHeight;
  cs.width = ScreenWidth;
    
  boxWidth = ScreenWidth / mapWidth;
  boxHeight = ScreenHeight / mapHeight;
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

function CreateMap()
{
  map = new Array(mapWidth);
  for(var x=0;x<mapWidth;x++)
  {
    map[x] = new Array(mapHeight);
    
    for(var y=0;y<mapHeight;y++)
    {
      map[x][y] = {sun:{power: 0.0, given: 0.0}, elm:{transparency: 1.0, obj: null}};
    }
  }
}

function ToggleObstacle(x,y)
{
  if(map[x][y].elm.transparency == 0.1)
  {
    ClearObstacle(x,y);
  }
  else
  {
    map[x][y].elm.transparency = 0.1;
  }    
}
function ClearObstacle(x,y)
{
  map[x][y].elm.transparency = 1.0;
}

function MouseClicked(event)
{
  var x = Math.floor(event.clientX / boxWidth);
  var y = mapHeight - Math.floor(event.clientY / boxHeight);
  
  ToggleObstacle(x,y);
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
    
    Update();
    
    Draw();
  }
  
  // Always keep asking for the next animation frame.
  window.requestAnimationFrame(GameLoop);
}

function Update()
{
  // Update sun rays spreading down. (Starting from bottom, going up row by row)
  for(var y=0;y<mapHeight;y++)
  {
    ComputeSunrays(y);
  }
  
  // Topmost row always gets filled up with new sun from the sky above. :) 
  for(var x=0;x<mapWidth;x++)
  {
    map[x][mapHeight-1].sun.power = 1.0;
    map[x][mapHeight-1].sun.given = 0.0;
  }
  
  if(randomizeElements)
  {
    var y = Math.floor(Math.random() * mapHeight);

    if(Math.random() < probability)
    {
      // Add obstacle at random position.
      var x = Math.floor(Math.random() * mapWidth);
      ToggleObstacle(x,y);
    }
    else
    {
      // Clear most obstacles for a random layer.
      for(var i=0;i<mapWidth/2;i++)
      {
        var x = Math.floor(Math.random() * mapWidth);
        ClearObstacle(x,y);
      }
    }
  }
}

// Compute sun rays for row y, and propagate it downwards.
function ComputeSunrays(y)
{
  // Spread out in all directions, to mimic the sun 'coming from all directions, but mainly from above'.
  // The transparency is applied when the sun is spread/propagated, meaning an element is receiving in full, 
  // but giving away only what seeps through the element.
  for(var x=0; x<mapWidth; x++)
  {
    var transparency = map[x][y].elm.transparency;
    var sun = map[x][y].sun;
    
    var sun = map[x][y].sun;
    var ga = sun.power * sunpowerGiveAway * transparency;
    
    // Give away to neighbour to the right.
    if(x == 0)
    {
      map[mapWidth - 1][y].sun.given += ga;
      sun.power -= ga;
    }
    else
    {
      map[x-1][y].sun.given += ga;
      sun.power -= ga;
    }
    
    // Give away to neighbour to the left.
    if(x + 1 == mapWidth)
    {
      map[0][y].sun.given += ga;
      sun.power -= ga;
    }
    else
    {
      map[x+1][y].sun.given += ga;
      sun.power -= ga;
    }
  }
  
  if(y - 1 >= 0)
  {
    if(y+1 == mapHeight)
    {
      var bp = 1;
    }
    
    // Propagate straight down.
    for(var x=0; x<mapWidth; x++)
    {
      var transparency = map[x][y].elm.transparency;
      var sun = map[x][y].sun;
      var total = (sun.power + sun.given) * transparency * sunpowerDiminish;
      sun.power = 0.0;
      sun.given = 0.0;
      
      map[x][y-1].sun.power = total;
      map[x][y-1].sun.given = 0.0;
    }
  }
}

function Draw()
{
  ctx.fillStyle="black"; 
  ctx.fillRect(0,0,ScreenWidth,ScreenHeight);
  
  ctx.save();
  {
    // Draw map.
    for(var y=0; y<mapHeight; y++) // every row
    {
      ctx.save();
      {
        ctx.translate(0, (mapHeight - y - 1)*boxHeight);
        
        for(var x=0; x<mapWidth; x++) // every column
        {
          var sun = map[x][y].sun;
          var intensity = sun.power * 255;

          ctx.save();
          {
            ctx.translate(x*boxWidth, 0);
            
            ctx.beginPath();
            ctx.rect(0, 0, boxWidth, boxHeight);
            ctx.fillStyle ='rgb(' + intensity + ',' + intensity + ',0)';
            ctx.strokeStyle  ='rgb(' + intensity + ',' + intensity + ',0)';
            ctx.fill();
            ctx.stroke();
            
            if(showData && boxWidth > 20 && boxHeight > 20)
            {
              ctx.font="9px Arial";
              //var inverse = Math.abs(255 - intensity);
              //ctx.fillStyle ='rgb(' + inverse + ',' + inverse + ',' + inverse + ')';
              ctx.fillStyle ='rgb(0,0,0)';
              ctx.fillText(intensity + " (" + x + "," + y + ")", boxWidth * 0.1, boxHeight * 0.1 + 9);
            }
          }
          ctx.restore();
        }
      }
      ctx.restore();
    }
  }
  ctx.restore();
}
