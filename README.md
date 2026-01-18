<p align="center"><em>🛠️ Learning DAPR through hands-on .NET apps</em></p>

## 📘 Document Guide

###   **Note**: 
- For getting demo ready for any milestone mentioned below, please refer to the "Git instructions" section in the end.

###  **Project Plan**
- Refer to: `Docs/DAPR App Dev Plan 1-Jan-2016.docx`  
- **Purpose:** High-level overview of the apps, features, and milestone roadmap.

---

### 1. **Milestone 1 – Build from Scratch**
- **Docs:**
    - Develop From Scratch: `App1-ClientToServerConsole/Docs/Milestone 1 – Develop from Scratch - Very Basic client server comm app.docx`  
- **Purpose:** Step-by-step instructions to build a basic client-server app using DAPR service invocation.  
- **Apps:**
  - **App1 (Client):** Sends requests to the server.  
  - **App1 (Server):** Receives requests and responds.  
- **Outcome:** Demonstrates simple service invocation between two apps using Dapr sidecar.

---

### 2. **Milestone 2 – State Management**
- **Docs:**
    - Develop From Scratch: `App1-ClientToServerConsole/Docs/Milestone 2 – Develop from Scratch - StateManagement apps.docx`  
    - See Demo: `App1-ClientToServerConsole/Docs/Milestone 2 – Demo from GitHub - StateManagement apps.docx`  
    - Learnings Summary: `Docs/Milestone 2 – Learning Summary - StateManagement apps.docx`  
- **Purpose:** Demonstrates saving, retrieving, and deleting state using Redis as the Dapr state store.  
- **Apps:**
  - **App1 (Client):** Issues state operations (save, get, delete).  
  - **Redis (State Store):** Persists application state.  
- **Outcome:** Shows how Dapr abstracts state management, enabling apps to persist and retrieve data without direct Redis code.

---

### 3. **Milestone 3 – Pub/Sub**
- **Docs:**
    - Develop From Scratch: `App2-PubSubConsole/Docs/Milestone 3 – Develop from Scratch – PubSub with Redis.docx`  
    - See Demo: `App2-PubSubConsole/Docs/Milestone 3 – Demo from GitHub – PubSub with Redis.docx`  
    - Learnings Summary: `Docs/Milestone 3 – Learning Summary – PubSub with Redis.docx`  
- **Purpose:** Demonstrates Dapr’s **Publish/Subscribe** capability for decoupled communication between services.  
- **Apps:**
  - **AppA (Publisher):** Publishes events to a topic.  
  - **AppC (Subscriber):** Consumes events and processes them.  
- **Outcome:** Showcases event-driven architecture with Redis Pub/Sub as the broker.

---

### 4. **Milestone 4 – Schedule binding (Cron) + Redis state**
- **Docs:**
    - Develop From Scratch: `App4-CronBindingConsole/Docs/Milestone_4_Develop_from_Scratch_Cron_binding_Redis_state.docx`  
    - See Demo: `App4-CronBindingConsole/Docs/Milestone4_DemoFromGitHub_CronBinding_RedisState.docx`  
    - Learnings Summary: `Docs/Milestone_4_Learning_Summary_Cron_binding_Redis_state_Revised.docx`  
- **Purpose:** Demonstrates Dapr’s input bindings (cron) triggering app logic on a schedule, with persisted state in Redis.  
- **Apps:**
  - **App4 (Cron Binding App):** Executes logic on a scheduled interval.  
  - **Redis (State Store):** Stores scheduled execution results.  
- **Outcome:** Shows how Dapr bindings integrate external triggers (cron) with app logic and durable state.

---

### 5. **Milestone 5 – Workflow Orchestration**
- **Docs:**
    - Develop From Scratch: `App5-WorkflowConsole/Docs/Milestone_5_Develop_from_Scratch_Workflow_Orchestration.docx`  
    - See Demo: `App5-WorkflowConsole/Docs/Milestone5_DemoFromGitHub_Workflow_Orchestration.docx`  
    - Learnings Summary: `Docs/Milestone_5_Learning_Summary_Workflow_Orchestration.docx`  
- **Purpose:** Demonstrates Dapr Workflow orchestration with multiple activities, durable state, and a status endpoint.  
- **Apps:**
  - **App5 (Workflow Orchestrator):** Defines the workflow (`OrderWorkflow`) and activities (`ValidateOrderActivity`, `ProcessPaymentActivity`, `SaveResultActivity`).  
  - **Client Scripts:**  
    - `run-App5-WorkflowConsole.bat` → Starts the server with Dapr.  
    - `invoke-App5Workflow.bat` → Schedules a new workflow instance.  
    - `status-App5Workflow.bat` → Queries workflow status and output.  
- **Outcome:** End‑to‑end orchestration demo where an order is validated, payment processed, result persisted to Redis state store, and status/output retrieved via a clean JSON endpoint.

---

### 6. **Milestone 6 – Secrets**
- **Docs:**
    - Develop From Scratch: `App6-Secrets/Docs/Milestone6_Develop_from_Scratch_Secrets.docx`  
    - See Demo: `App6-Secrets/Docs/Milestone6_DemoFromGitHub_Secrets.docx`  
    - Learning Summary: `Docs/Milestone_6_Learning_Summary_Secrets.docx`  
- **Purpose:** Demonstrates secure secret retrieval using Dapr’s Secrets building block.  
- **Apps:**
  - **App6 (Secrets Client):** Retrieves a secret (`mysql-password`) from a local file-based secret store.  
- **Outcome:** Shows how secrets can be securely accessed without hardcoding them in application code.  
  In real-world scenarios, the local file secret store can be replaced with managed providers like **Azure Key Vault**, **AWS Secrets Manager**, or **HashiCorp Vault** by updating only the Dapr component YAML.

---

### 7. Milestone 7 – Observability
- **Docs:**
    - Develop From Scratch: `App1-ClientToServerConsole/Docs/Milestone7_Develop_from_Scratch_Observability.docx`
    - See Demo: `App1-ClientToServerConsole/Docs/Milestone7_DemoFromGitHub_Observability.docx`
    - Learning Summary: `Docs/Milestone_7_Learning_Summary_Observability.docx`
- **Purpose:** Demonstrates Dapr’s observability features using Zipkin
- **Apps:**
  - **AppA (Client):** Initiates service calls
  - **AppB (Server):** Receives calls and emits traces
- **Outcome:** Shows how Dapr automatically emits traces and logs without modifying app code

---


#### 📦 Git instructions (for readers)

Use these commands to get a specific milestone and run its demo. Replace placeholders as shown.

1. ***Clone the repository***
   ```powershell
   git clone <repo-url>   
    - i.e. git clone https://github.com/SudhirKirloskar/DAPR-HandsOn.git
   cd MyDaprApps

2. ***Checkout the required milestone tag***
  - git checkout milestone-<n>
    - Example:
      - For Milestone 3 (Pub/Sub): 
        - git checkout milestone-3
      - For Milestone 5 (Workflow): 
        - git checkout milestone-5
      - For Milestone 6 (Secrets):
        - git checkout milestone-6
  - Read that Milestone's Docs section mentioned above and follow the document described in 'See Demo' point
