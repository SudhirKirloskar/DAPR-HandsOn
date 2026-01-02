# DAPR Hands-On Repository

This repository contains demo applications and documentation to help you understand and simulate key features of **DAPR (Distributed Application Runtime)** using .NET console apps.

---

## 📘 Document Guide

### 1. **Project Plan**
- Refer to: `App1-ClientToServerConsole/Docs/DAPR App Dev Plan 1-Jan-2016.docx`  
- **Purpose:** High-level overview of the apps, features, and milestone roadmap.

---

### 2. **Milestone 1 – Build from Scratch**
- Refer to: `App1-ClientToServerConsole/Docs/Milestone 1 – Develop from Scratch - Very Basic client server comm app.docx`  
- **Purpose:** Step-by-step instructions to build a basic client-server app using DAPR service invocation.

---

### 3. **Milestone 2 – State Management**
- From Scratch: `App1-ClientToServerConsole/Docs/Milestone 2 – Develop from Scratch - StateManagement apps.docx`  
- Demo from GitHub: `App1-ClientToServerConsole/Docs/Milestone 2 – Demo from GitHub - StateManagement apps.docx`  
- Learning Summary: `App1-ClientToServerConsole/Docs/Milestone 2 – Learning Summary - StateManagement apps.docx`  
- **Purpose:** Demonstrates saving, retrieving, and deleting state using Redis as the Dapr state store.

---

### 4. **Milestone 3 – Pub/Sub**
- From Scratch: `App2-PubSubConsole/Docs/Milestone 3 – Develop from Scratch – PubSub with Redis.docx`  
- Demo from GitHub: `App2-PubSubConsole/Docs/Milestone 3 – Demo from GitHub – PubSub with Redis.docx`  
- Learning Summary: `App2-PubSubConsole/Docs/Milestone 3 – Learning Summary – PubSub with Redis.docx`  
- **Purpose:** Demonstrates Dapr’s **Publish/Subscribe** capability for decoupled communication between services.  
- **Apps:**
  - **AppA (Publisher):** Publishes events to a topic.
  - **AppC (Subscriber):** Consumes events and processes them.
- **Outcome:** Showcases event-driven architecture with Redis Pub/Sub as the broker.

---

## 🛠️ How to Get Started

- If you want to **build everything yourself**, follow the “Develop from Scratch” documents.
- If you want to **quickly run a demo**, follow the “Demo from GitHub” document and checkout the appropriate milestone tag.

---

## 🎯 Next Steps

I recommend starting with **Milestone 1** to understand basic service invocation, then progressing to **Milestone 2** for state management.  
**Milestone 3 (Pub/Sub)** is now complete. The next checkpoints will cover **Bindings**, **Workflows**, **Secrets**, and **Observability**.

---

**Happy learning!**
