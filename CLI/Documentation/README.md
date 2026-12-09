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
suffix (the line you run), and attached description of 

This document will not explain each command, refer to the attached description.. 

### Esc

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