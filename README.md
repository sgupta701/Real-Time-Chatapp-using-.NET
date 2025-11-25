# ChatApp -- Simple Real-Time Chat System (TCP + WPF GUI)

This project is a lightweight real-time chat application built using  
**C#**, **.NET**, **TCP sockets**, and a **WPF-based GUI**.

It includes:

- **A TCP Server**
- **A WPF Chat Client** (with chat bubbles, auto-scroll, Enter-to-send, and username setup)
- **Login authentication (username + password)**

The system supports multiple users connecting to the same server and exchanging messages instantly.

---

## 🚀 Features

### ✔ Login System (Server-Based)
Before joining the chat, users must log in using:

- Username  
- Password  

The server verifies login details from a simple in-memory credentials list. 
Only authenticated users are allowed to access the chat window.

<p align="center">
  <img src="screenshots/login_1.png" width="400">
  <br>
  <em>Img 1: Login User1</em>
</p>

<p align="center">
  <img src="screenshots/login_2.png" width="400">
  <br>
  <em>Img 2: Login User2</em>
</p>



### ✔ Chat Setup
- Set up both chats after logging in

<p align="center">
  <img src="screenshots/setup_1.png" width="400">
  <br>
  <em>Img 3: Chat Setup User1</em>
</p>

<p align="center">
  <img src="screenshots/setup_2.png" width="400">
  <br>
  <em>Img 4: Chat Setup User2</em>
</p>

### ✔ GUI Chat Client (WPF)
- Chat bubbles (left = incoming, right = outgoing)  
- Auto scroll  
- Clean UI  
- Enter key to send  

### ✔ Real-Time Messaging
Messages are sent through a central TCP server and broadcast to all connected clients.

<p align="center">
  <img src="screenshots/chat_1.png" width="400">
  <br>
  <em>Img 5: Real-Time Messaging</em>
</p>

<p align="center">
  <img src="screenshots/chat_2.png" width="400">
  <br>
  <em>Img 6: Real-Time Messaging </em>
</p>


### ✔ Multi-Client Support
Any number of clients can connect to the same server.

---

## 📁 Project Structure

```
chatapp/
│
├── ChatServer/
│   └── Program.cs
│
├── ChatClient/
│   └── Program.cs
│
├── ChatGUIClient/
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   ├── NameWindow.xaml
│   ├── NameWindow.xaml.cs
│   ├── LoginWindow.xaml
│   └── LoginWindow.xaml.cs
│
└── *.csproj files for each project
```

---

## 🏃 How to Run

### 1. Start the Server

```bash
cd ChatServer
dotnet run
```

Expected output:

```
Server started on port 5000...
```

---

### 2. Start the GUI Chat Client

```bash
cd ChatGUIClient
dotnet run
```

You will first see the **Login window**.  
Enter your username and password.

If login succeeds, the chat screen opens.  
Enter:

- your display name  
- your friend's display name  

Then begin chatting.

---

## ⚙ How It Works

- Each client connects to **127.0.0.1:5000**
- On connection, the client sends login credentials
- The server verifies them and only then allows the chat to start
- Messages are sent as `username: message`
- Server broadcasts every message to all connected clients
- GUI filters out your own echoed messages so they don’t appear twice

---

## 🔒 Login Implementation Overview

- The server maintains a simple credential store (dictionary/file/db)
- When the client connects, it sends:  
  `LOGIN|username|password`
- Server checks credentials
- If valid → sends `LOGIN_SUCCESS` and enables chat  
- If invalid → sends `LOGIN_FAILED` and closes the connection  
- No signup window yet — users must use pre-defined credentials

---

