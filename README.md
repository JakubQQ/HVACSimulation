# HVAC System Cascade PID Simulation
<p align="center">
  <img src="https://github.com/user-attachments/assets/96ebf6b7-1d84-4a75-b34e-fa8aff3a29f1" alt="Main Simulation UI" width="700"/>
</p>
I made this project for my studies but also to understand control theory better.
It is a C# Windows Forms application that simulates an HVAC system using PID control architecture.
This project demonstrates how to control room temperature by managing intermediate variables to achive stable and efficient climate control.
It utilizes two PID controllers working in tandem:
Outer Loop (PI controller): Monitors the room temperature and calculates the required supply air temperature to maintain setpoint.
Inner Loop (PID controller): Monitors the actual supply air temperature and adjusts the heating/cooling valves to meet the taget set by outer loop.
Dynamic Simulation
Other than that I implemented dynamic simulation (model of changing temperatures based on time constants for both the ventilation and room).
Fault Simulation and safety
I also implemented fault simulation an interactive UI to simulate common HVAC issues (Fire alarm, Frost protection (both for bypass and water heater), Filter clogging warnings).
<p align="center">
  <img src="https://github.com/user-attachments/assets/2e51ca1f-33ab-4bbe-840a-1e6833d304b8" alt="Fault Monitoring UI" width="700"/>
</p>
There is also and option to adjust setpoints and other parameters via Windows Forms.
<p align="center">
  <img src="https://github.com/user-attachments/assets/0a3c17c6-e2ee-4b28-8ee9-698dd0e82cf9" alt="Parameter Adjustment" width="500"/>
</p>
