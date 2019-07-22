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
 *    This is an example of how to get content of the directory Documents\YourOwnScreenSaver. 
 *    It preloads the available images (png, jpg, gif) and draw them when they have finished loading.
 *    
 *    It scale down big images and scale up small images to cover as much of the screen as possible.
 * 
 *    scaleUp - Set to false if you dont want to scale up lowres images.
 * 
 *    This is the magic line:
 *      jsYossGeneral.getHomeDirectoryFiles("*.jpg|*.png|*.gif");
 *    See an extensive list of functionality in the jsYossGeneral package online, at 
 *      http://app.madskullcreations.com/yoss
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

var fps = 4;
var fpsInterval = 1000 / fps; // milliseconds.

var totalPreloadCount = 0;      // Total nbr of images to preload.
var finishedLoadingCount = 0;   // How many of them has finished loading.

var fileNames = [];   // Array of file names of jpg and png files in your Documents\YourOwnScreenSaver folder.
var yossImages = [];  // Array of the images when they have finished loading.
var scaleUp = false;   // Set to false if you dont want to scale up lowres images.

var currentImageNr = -1;            // Which image in the array yossImages are currently visible.
var changeImageEvery = 1000;        // milliseconds.
var lastChange = -changeImageEvery; // Just to make sure it flips to the first image at once.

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
    
  // Note: It show the first frame of a gif, but does not animate it.
  var imgs = jsYossGeneral.getHomeDirectoryFiles("*.jpg|*.png|*.gif");
  fileNames = imgs.split(";");
    
  fileNames.forEach(function(item, index){
    yossImages.push(PreloadImage(item));
  });
  
  // Fetch the html element with the id 'canvas'. This is where we will do all drawing.
  var c=document.getElementById("canvas");
  ctx=c.getContext("2d");
    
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
    
    if(lastChange + changeImageEvery < Now)
    {
      // Time to switch image.
      lastChange = Now;
      currentImageNr++;
      
      if(currentImageNr >= yossImages.length)
      {
        currentImageNr = 0;
      }
    }
    
    Draw(ctx);
  }
  
  // Always keep asking for the next animation frame.
  window.requestAnimationFrame(GameLoop);
}

function PreloadImage(url)
{
  totalPreloadCount++;
  
  var img = new Image();
  img.onload = function() {
    // When the image is loaded we draw it once, to trigger unpacking of the image file into the graphic memory. 
    // This is true for at least .png files, and is good for big images, where the framerate could suffer the moment the image gets drawn
    // for the first time.
    ctx.drawImage(img,32 + (finishedLoadingCount * 43),42,42,42);
    finishedLoadingCount++;
  };
  
  img.src = url;

  return img;
}

function Draw(ctx)
{
  // Don't draw anything until all images are preloaded.
  if(finishedLoadingCount => totalPreloadCount)
  {
    var img = yossImages[currentImageNr];
    
    var w = img.width;
    var h = img.height;
    var wRatio = 1;
    var hRatio = 1;
    
    var xOffset = 0;
    var yOffset = 0;
    
    // Make sure the image fits both width and height, keeping the ratio.
    if(scaleUp)
    {
      if(w < ScreenWidth)
      {
        wRatio = ScreenWidth / w;
        w = w * wRatio;
        h = h * wRatio;
      }
      if(h < ScreenHeight)
      {
        hRatio = ScreenHeight / h;
        w = w * hRatio;
        h = h * hRatio;
      }
    }
     
    // If the image is bigger than the screen, or if the up-scaling scaled x or y too much, let's scale down.
    if(w > ScreenWidth)
    {
      wRatio = ScreenWidth / w;
      w = w * wRatio;
      h = h * wRatio;
    }
    if(h > ScreenHeight)
    {
      hRatio = ScreenHeight / h;
      w = w * hRatio;
      h = h * hRatio;
    }

    // Center image. (Small images not scaled up, or big long or very high images)
    if(w < ScreenWidth)
      xOffset = ScreenWidth / 2 - w / 2;
    if(h < ScreenHeight)
      yOffset = ScreenHeight / 2 - h / 2;
    
    // Draw a semitransparent black on each frame to slowly erase the old pictures. 
    ctx.fillStyle = "rgba(0, 0, 0, 0.1)"; 
    ctx.fillRect(0,0,ScreenWidth,ScreenHeight);
    
    // Draw current image each frame to keep it sharp.
    ctx.drawImage(img,xOffset,yOffset,w,h);  
  }
}
