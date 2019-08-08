// Strictly check for source code errors.
"use strict";
  
/**
 * This javascript has been designed to run with the app "Your Own Screen Saver". 
 * It is open source and free to use. Please leave these lines as a reference in code if you modify it. 
 * Programmer: Jon Lennryd 2019.
 * 
 * See more code examples at http://app.madskullcreations.com/yoss to get a better understanding about events and 
 * how to use the screen saver in different ways!
 *
 * What's this? 
 *  This is a lawnmower cutting grass! There are some bushes spread out over the garden, acting as obstacles, 
 *  and the screen border are the border of the garden. 
 *  The lawnmower itself is the actual experiment; I try to mimic a real autonomous lawnmower, with it's limited ways 
 *  of detecting it's surroundings. It has two sensors, one at each side of the mower. They simply detect the reddish color 
 *  of the bushes, and they detect the borders of the screen. When they do so, the mower stops, back up, rotate, and start forward again.
 *  That's it. There are just about a million different tweaks possible to do in the code, so go ahead! :)
 * 
 *  Code is based on the yoss_controlling_framerate.js, so take a look at that piece of code first 
 *  if you find this code massive and hard to understand.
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

// Grass and bushes are here.
var hiddenCanvas = document.createElement('canvas');
var hiddenCtx = hiddenCanvas.getContext("2d");

var grassInitialHeight = 128;
var grassRandomInitial = 32;
var grassArray;
var height = 16; // The grassplane consist of tiles, this is the number of tiles in y.
var width = 32;
var boxWidth;
var boxHeight;
var growSpeed = 1;  // Grass gets greener by time. 
var lastGrowX = 0;  // It grows, slowly. Tile by tile.
var lastGrowY = 0;

var maxBushes = 16;
var minBushes = 6;
var maxBushRadius = 128;
var minBushRadius = 65;
var bushes = new Array();   // Bushes are stiff as stone in this simulation. :)
var borders = new Array();  // The borders are the wire in the ground, so the lawnmower can pass it some distance if needed.

var lawnmower;
var fancyMessage = "";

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
  
  SetupGarden();
  SetupLawnmower();
  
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
  
  boxWidth = ScreenWidth / width;
  boxHeight = ScreenHeight / height;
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

function SetupGarden()
{
  grassArray = new Array(width);
  for(var x=0;x<width;x++)
  {
    grassArray[x] = new Array(height);
    
    for(var y=0;y<height;y++)
    {
      grassArray[x][y] = grassInitialHeight + Math.floor(Math.random() * (grassRandomInitial));
    }
  }
  
  var b = minBushes + Math.floor(Math.random() * (maxBushes-minBushes));
  for(var i=0; i<b; i++)
  {
    var bush = new Object();
    bush.Radius = minBushRadius + Math.floor(Math.random() * (maxBushRadius - minBushRadius));
    bush.X = Math.floor(Math.random() * ScreenWidth);
    bush.Y = Math.floor(Math.random() * ScreenHeight);
    
    bushes.push(bush);
  }
  
  ctx.fillStyle = "rgba(0, " + grassInitialHeight + ", 0, 1.0)"; 
  ctx.fillRect(0,0,ScreenWidth,ScreenHeight);  
}

function SetupLawnmower()
{
  lawnmower = new Object();
    
  lawnmower.State = "Init";
  // Used to keep track of a specific mission, like backing up, then rotate, then starting again.
  lawnmower.Mission = {Reason: "sunny day"};  // Content depenes on State.
  lawnmower.PanicLevel = 0;
  lawnmower.FreeRunCounter = 0;   // Increase for each grass tile it is cutting. Reset to zero when hitting an obstacle.
  
  lawnmower.Radius = 64;
  lawnmower.Alpha = 0.6;
  
  // Not degrees, radians.
  lawnmower.Direction = Math.floor(Math.random() * oneDegree * 360);
  
  lawnmower.MaxSpeed = 7;
  lawnmower.CurrentSpeed = lawnmower.MaxSpeed;
    
  lawnmower.CutHeight = 64; // The green value of rgb. Darker means shorter.
  lawnmower.lastCutX = -1;
  lawnmower.lastCutY = -1;

    
  UpdateColPoints();
  
  // Planering: 
  // Gräset ska ju växa.. Det kan vara ett rutnät som uppdateras i en loop, typ en ruta per loop. Så ökas rutans värde med ett.
  // Gräsklipparen ska ha 2 mätpunkter, en på var sida.
  //  Om endast en träffar en buske, kan den backa och vrida 90 grader för att 'studsa', vilket brukar fungera rätt bra.
  //  Om båda träffar en buske, får den backa och vrida sig 180 grader.
  //  -I båda fallen gör den ett slumpmässigt avdrag/tillskott på max 20 grader, för att undvika att den fastnar i ett mönster.
}

function UpdateColPoints()
{
  var left = lawnmower.Direction - 90 * oneDegree;
  if(left < 0)
    left += oneDegree * 360;
  var right = lawnmower.Direction + 90 * oneDegree;
  if(right > oneDegree * 360)
    right -= oneDegree * 360;
  
  lawnmower.ColPointLeft = {
      X: Math.cos(left) * lawnmower.Radius * 0.8,
      Y: Math.sin(left) * lawnmower.Radius * 0.8,
    };
  lawnmower.ColPointRight = {
      X: Math.cos(right) * lawnmower.Radius * 0.8,
      Y: Math.sin(right) * lawnmower.Radius * 0.8,
    };
}

function TurnAroundish()
{
  return (120 + Math.floor(Math.random() * 60) + lawnmower.PanicLevel * 2) * oneDegree;
}
function GetNinetyishRotation()
{
  if(Math.random() < 0.1)
  {
    // Just sometimes try to have a smaller degree. This can help it get free from some narrow passages.
    return (20 + Math.floor(Math.random() * 25)) * oneDegree;
  }
  if(Math.random() < 0.1)
  {
    // Then just sometimes try turning around. This can help it find new routes.
    return (120 + Math.floor(Math.random() * 60)) * oneDegree;
  }

  var maxDiff = 20 + lawnmower.PanicLevel * 2;  
  return ((90 - maxDiff) + Math.floor(Math.random() * maxDiff * 2)) * oneDegree;
}
function GetFortyFivishRotation()
{
  var maxDiff = 5 + lawnmower.PanicLevel;  
  return ((45 - maxDiff) + Math.floor(Math.random() * maxDiff * 2)) * oneDegree;
}
function UpdatePixelData()
{
  lawnmower.pixelData = {
    Left: hiddenCtx.getImageData(
      lawnmower.X + lawnmower.ColPointLeft.X, lawnmower.Y + lawnmower.ColPointLeft.Y, 1, 1).data,
    Right: hiddenCtx.getImageData(
      lawnmower.X + lawnmower.ColPointRight.X, lawnmower.Y + lawnmower.ColPointRight.Y, 1, 1).data,
    Fence: false
  };
  
  if(lawnmower.X + lawnmower.ColPointLeft.X < 0 ||
    lawnmower.X + lawnmower.ColPointLeft.X > ScreenWidth ||
    lawnmower.Y + lawnmower.ColPointLeft.Y < 0 ||
    lawnmower.Y + lawnmower.ColPointLeft.Y > ScreenHeight)
  {
    // We hit the 'hard' border, the screen border, with the left point. Turn 90 degree as if it hit the wire.
    lawnmower.pixelData.Left[0] = 255; // very red.
    lawnmower.pixelData.Fence = true;
  }
  else if(lawnmower.X + lawnmower.ColPointRight.X < 0 ||
    lawnmower.X + lawnmower.ColPointRight.X > ScreenWidth ||
    lawnmower.Y + lawnmower.ColPointRight.Y < 0 ||
    lawnmower.Y + lawnmower.ColPointRight.Y > ScreenHeight)
  {
    // We hit the 'hard' border, the screen border, with the right point. Turn 90 degree as if it hit the wire.
    lawnmower.pixelData.Right[0] = 255; // very red.
    lawnmower.pixelData.Fence = true;
  }
}
function CutGrass()
{
  var x = Math.floor(lawnmower.X / boxWidth);
  var y = Math.floor(lawnmower.Y / boxHeight);
  
  if(x >= width)
    x = width - 1;
  if(y >= height)
    y = height - 1;
  if(x < 0)
    x = 0;
  if(y < 0)
    y = 0;
  
  if(x != lawnmower.lastCutX || y != lawnmower.lastCutY)
  {
    var cut = grassArray[x][y] * 0.3; // The blade is not 100% effective.
        
    grassArray[x][y] -= cut;
    if(grassArray[x][y] < lawnmower.CutHeight)
    {
      // It cannot cut lower than the height of the lawnmower.
      grassArray[x][y] = lawnmower.CutHeight;
    }
    
    if(lawnmower.PanicLevel > 0)
      lawnmower.PanicLevel--;
    
    lawnmower.FreeRunCounter++;
  }
  
  lawnmower.lastCutX = x;
  lawnmower.lastCutY = y;
}
function HitSomething(direction)
{
  var rad;
  if(lawnmower.FreeRunCounter > 4 && Math.random() < 0.7) // Not always.
  {
    // It has been moving in a straight line a lot now, probably an open area in need of cutting. 
    // So try to turn around like 180 or 200 degrees and try to backtrace.
    rad = TurnAroundish();
    fancyMessage = "Open area";
  }
  else if(lawnmower.FreeRunCounter < 3)
  {
    // It hit something, again. Seem to be a crowded place. Try rotating a smaller degree to see if it can find a way out.
    rad = GetFortyFivishRotation();
    fancyMessage = "Crowded place";
    lawnmower.PanicLevel += 2;
  }
  else
  {
    rad = GetNinetyishRotation();
    fancyMessage = "Just bouncing";
  }

  lawnmower.State = "BackingUp";
  lawnmower.Mission = {
    DistanceLeft: 50,
    Rotate: rad,
    Reason: direction};
  lawnmower.PanicLevel++;
  lawnmower.FreeRunCounter = 0;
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
  MoveLawnmover();
  
  // Let the grass grow.
  grassArray[lastGrowX][lastGrowY] += growSpeed;
  if(grassArray[lastGrowX][lastGrowY] > 255)
    grassArray[lastGrowX][lastGrowY] = 255;
  
  lastGrowX++;
  if(lastGrowX >= width)
  {
    lastGrowX = 0;
    lastGrowY++;
    if(lastGrowY >= height)
      lastGrowY = 0;
  }
}

function MoveLawnmover()
{
  if(lawnmower.State == "Init")
  {
    lawnmower.X = 64 + Math.floor(Math.random() * (ScreenWidth - 128));
    lawnmower.Y = 64 + Math.floor(Math.random() * (ScreenHeight - 128));
    lawnmower.PanicLevel = 0;
    lawnmower.State = "Mowing";
  }
  else if(lawnmower.State == "Mowing")
  {
    if(lawnmower.X + lawnmower.ColPointLeft.X < 0 ||
      lawnmower.X + lawnmower.ColPointLeft.X > ScreenWidth ||
      lawnmower.Y + lawnmower.ColPointLeft.Y < 0 ||
      lawnmower.Y + lawnmower.ColPointLeft.Y > ScreenHeight)
    {
      // We hit the 'hard' border, the screen border, with the left point. Turn 90 degree as if it hit the wire.
      HitSomething("ObstacleLeft");
    }
    else if(lawnmower.X + lawnmower.ColPointRight.X < 0 ||
      lawnmower.X + lawnmower.ColPointRight.X > ScreenWidth ||
      lawnmower.Y + lawnmower.ColPointRight.Y < 0 ||
      lawnmower.Y + lawnmower.ColPointRight.Y > ScreenHeight)
    {
      // We hit the 'hard' border, the screen border, with the right point. Turn 90 degree as if it hit the wire.
      HitSomething("ObstacleRight");
    }
    else
    {
      // We are fetching pixeldata from the hidden canvas, where only bushes and grass exists, no lawnmower.
      UpdatePixelData();
      
      var redLeft = lawnmower.pixelData.Left[0];
      // var greenLeft = lawnmower.pixelData.Left[1];
      var redRight = lawnmower.pixelData.Right[0];
      // var greenRight = lawnmower.pixelData.Right[1];
      
      if(redLeft > 0)
      {
        // It's a terrible bush to the left. Do something!
        HitSomething("ObstacleLeft");
      }
      else if(redRight > 0)
      {
        // It's a terrible bush to the right. Do something!
        HitSomething("ObstacleRight");
      }
      else
      {
        // We are safely lawnmowing on the grass.
        var x = Math.cos(lawnmower.Direction) * lawnmower.CurrentSpeed;
        var y = Math.sin(lawnmower.Direction) * lawnmower.CurrentSpeed;
        
        lawnmower.X += x;
        lawnmower.Y += y;
                
        CutGrass();
      }
    }
  }
  else if(lawnmower.State == "BackingUp")
  {
    if(lawnmower.Mission.DistanceLeft > 0)
    {
      var x = Math.cos(lawnmower.Direction - 180 * oneDegree) * lawnmower.CurrentSpeed;
      var y = Math.sin(lawnmower.Direction - 180 * oneDegree) * lawnmower.CurrentSpeed;

      lawnmower.Mission.DistanceLeft -= lawnmower.CurrentSpeed;

      lawnmower.X += x;
      lawnmower.Y += y;
      
      UpdatePixelData();
      var redLeft = lawnmower.pixelData.Left[0];
      var redRight = lawnmower.pixelData.Right[0];
      
      if(redLeft > 0 || redRight > 0)
      {
        // We are in deep shit. The lawnmover are trying to back out of something, but hits a new obstacle. 
        // Stop, rotate some random direction and try to go forward. Increase panic with one.
        lawnmower.Mission.DistanceLeft = 0;
        lawnmower.PanicLevel++;
      }
    }
    else
    {
      // Backing up done. Start rotation.
      if(lawnmower.Mission.Reason == "ObstacleLeft")
      {
        var change = lawnmower.Mission.Rotate / 40;
        if(change < 0.1)
          change = 0.1;
        
        lawnmower.Direction += change;
        lawnmower.Mission.Rotate -= change;
        
        if(lawnmower.Mission.Rotate <= 0)
        {
          // Rotation done. Start forward again.
          lawnmower.State = "Mowing";
        }
      }
      else //if(lawnmower.Mission.Reason == "ObstacleRight")
      {
        var change = lawnmower.Mission.Rotate / 40;
        if(change < 0.1)
          change = 0.1;
        
        lawnmower.Direction -= change;
        lawnmower.Mission.Rotate -= change;
        
        if(lawnmower.Mission.Rotate <= 0)
        {
          // Rotation done. Start forward again.
          lawnmower.State = "Mowing";
        }
      }
      
      UpdateColPoints();
    }
  }
  
  if(lawnmower.PanicLevel > 50)
  {
    // Lawnmower helplessly stuck. Reposition it. (In real life it starts to beep and await owner to resolve.)
    lawnmower.State = "Init";
    fancyMessage = "There is no hope. Restarting.";
  }
}

// Draw everything.
function Draw()
{
  hiddenCtx.save();
  {
    // Draw grass.
    for(var y=0; y<height; y++) // every row
    {
      for(var x=0; x<width; x++) // every column
      {
        var grassHeight = grassArray[x][y];
        hiddenCtx.beginPath();
        hiddenCtx.rect(x*boxWidth, y*boxHeight, boxWidth, boxHeight);
        hiddenCtx.fillStyle ='rgb(0,' + grassHeight + ',0)';
        hiddenCtx.fill();
      }
    }
    
    // Draw bushes
    for(var i=0; i<bushes.length; i++)
    {
      var bush = bushes[i];
      
      hiddenCtx.beginPath();
      hiddenCtx.arc(bush.X, bush.Y, bush.Radius, 0, 2 * Math.PI);
      
      hiddenCtx.fillStyle = "rgba(" + 64 + ", " + 128 + ", " + 42 + ", 1)";
      hiddenCtx.fill();
    }
  }
  hiddenCtx.restore();
  
  ctx.save();
  {
    // Draw the hidden canvas onto our visible canvas.
    ctx.drawImage(hiddenCanvas, 0, 0, ScreenWidth, ScreenHeight, 0, 0, ScreenWidth, ScreenHeight);
        
    // Draw lawnmower
    ctx.save();
    {
      ctx.beginPath();
      ctx.arc(lawnmower.X, lawnmower.Y, lawnmower.Radius, 0, 2 * Math.PI);
      
      ctx.fillStyle = "rgba(" + 32 + ", " + 16 + ", " + 255 + ", " + lawnmower.Alpha + ")";
      ctx.fill();


      ctx.translate(lawnmower.X, lawnmower.Y);
        ctx.save();
        {
          ctx.rotate(lawnmower.Direction); // Rotate around the center of the lawnmower.
            ctx.beginPath();
            ctx.moveTo(0, 0);
            ctx.lineTo(lawnmower.Radius * 0.8, 0);
            ctx.lineWidth = "5";
            ctx.strokeStyle = "rgba(" + 255 + ", " + 255 + ", " + 255 + ", " + lawnmower.Alpha + ")";
            ctx.stroke(); 
        }
        ctx.restore();
          
        ctx.lineWidth = "3";
        ctx.beginPath();
        ctx.moveTo(0, 0);
        ctx.lineTo(lawnmower.ColPointRight.X, lawnmower.ColPointRight.Y);
        ctx.strokeStyle = "rgba(" + 64 + ", " + 255 + ", " + 64 + ", " + lawnmower.Alpha + ")";
        ctx.stroke(); 

        ctx.beginPath();
        ctx.moveTo(0, 0);
        ctx.lineTo(lawnmower.ColPointLeft.X, lawnmower.ColPointLeft.Y);
        ctx.strokeStyle = "rgba(" + 255 + ", " + 64 + ", " + 64 + ", " + lawnmower.Alpha + ")";
        ctx.stroke(); 
          
    }
    ctx.restore();
  }
  ctx.restore();
  
  ctx.fillStyle="#fff";
  ctx.font="25px Arial";
  ctx.fillText("Panic: " + lawnmower.PanicLevel + " " + fancyMessage, 10, 10 + 25);
}
