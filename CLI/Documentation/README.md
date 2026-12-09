Gavin R | 12/08/2026 <br>
Simulated Render Queue: Algorithms Datastructures Final <br>

# Preamble:
<see> 

The code behind the render queue is fragile--the full thing was only written in two days. The 
architecture has not changed after my first revision, in which my architecture diagrams where 
incomplete in of themselves. The code lacks several nessessities, you cannot shut the farm down 
after it is started, and error handling or documentation are minimal. 

The code does work if you use it "correctly", which is a technical way in saying its only really 
useful if you read a manual. 

Still, I had used this project as an excuse to better expand my skillset. This was my first time 
using the Windows Form API, and this was a good refresher in asyncronous multithreading in C#.

# Description



# Usage
The command runner was intentionally left very simple. You cannot pass arguments, and 

## Important Commands: 
### Help
The <code>help</code> command displays a list of all avalable commands. Each command has its name, 
suffix (the line you run), and attached description of what each command does.

This document will not explain each command, refer to the attached description. 

### Esc
The <code>esc</code> command acts as an escape hatch when you want to close the program. 

## Projects
Projects in this system represent a production project, which contains its own animation timeline. 
They define the scene which contains the animated timeline the renderer would be pulling from 
during the render process.

### Create projects
To create a project, you can use <code>mkproj</code>

There are two required arguments: 

- Project Name: 
- project Description:

Optionally, you are also given the ability to assign an output directory. This implimentation 
currently works by calling another command on the backend, so you would need to pass the project 
name again. 

### View projects
To view a list of all current projects, you can use <code>getproj</code>.

## Jobs
Render jobs represent the task that should be sent to the renderer. Each job has a frame range

### Create a Job:
To create a job, you can use <code>mkjob</code>

There are four required arguments:

- ProjectName: Name of the project to render
- StartFrame: First frame to render in the timeline
- EndFrame: Last frame to render. Note that 1 second of animation is generally 24 frames.
- JobPriority: The priority passed to the render queue. Default value is set to 50. 

Once this is ran, the job will be sent to the render queue. If you have yet started the farm, via
<code>farm s</code>, you can view the newly created task via <code>getjob enq</code>. 

EX: 
```
CLI:
getjob enq
Jobs Enqueud:
     - N:test12/8/2026 16:48:08  ID: 60a05b2d-a948-44cf-b63e-c43fca59c1f8 Pri: 50 R: (0-24) D: 12/8/2026 16:48:08 -07:00 S: Pending
```

If the farm is running, the farm may have already dequeued the job from the render queue, depending
on whenever there is an idle worker. In this case, you can use <code>getjob pro</code> to fetch a
list of all processing commands.

## The Render Farm 

### Farm Startup
You can use <code>farm s</code> to start the render farm. Once the farm is started, the node 
schedular will fire up all the workers, and begin taking jobs from the render queue. To indicate
the farm is online, <b>"[RUNNING]"</b> will be printed above each request. 

I have not added a stopping mechanism. Once the farm is online, it cannot be deactivated. 

#### NOTE: 
Upon the intake of a new job, the program will open the render output directory automatically. This
makes it easy to watch the files being instanciated in real time, however it may get overwhelming 
if you have enqueud a lot of short jobs. 