# VRSerenium

A VR space for short relaxation and meditation sessions, built in Unity.

This is the VR module I built for **Serenium**, a wellness system our team made that won **1st place at InnoTech 2025**.

[Demo Video](https://drive.google.com/file/d/1PmfUK1KsBBCKbYUmhS6BPJCFK_jdwkP1/view?usp=sharing) | [Portfolio](https://rajatkush.itch.io/portfolio)

---

## Why I built this

Serenium is a team project. My part was the VR side of it: a place where someone can put on a headset, shut out the noise around them, and take a few minutes to breathe and settle down.

I had people dealing with stress and anxiety in mind while building it. VR is good for this because it removes real-world distractions completely. It's meant for short sessions though, since long hours in a headset aren't a good idea.

This is a relaxation tool, not a medical treatment.

---

## What it does

**Two scenes, day and night.** You pick which one you want from inside VR using the controller.

**Guided breathing (night scene).** There's a breathing orb that walks you through the 4-7-8 technique: inhale, hold, exhale. The orb shrinks while you inhale, stays still while you hold, and grows while you exhale. You just follow the orb instead of counting in your head.

**Sound you can change.** You can switch between relaxing music and calming frequencies. There are also nature sounds like rain and birds, and you can turn each of them on or off.

**Exercise demo.** A 3D character does an exercise in front of you, and you copy it.

**Something to play with.** There's a ball and a cube you can pick up, throw, rotate, or just play catch with. It's a small thing, but it gives your hands something to do.

---

## Built with

- Unity 2022 and C#
- Universal Render Pipeline (URP)
- XR Interaction Toolkit and its related plugins
- Tested on Meta Quest 2

I've only tested it on Quest 2, so I can't say for sure how it runs on other Quest models.

---

## Screenshots

![Scene Selection](Screenshots/scene_selection.png)
![Day Scene](Screenshots/day_scene.png)
![Night Scene with Breathing Orb](Screenshots/night_breathing_orb.png)
![Exercise Demonstration](Screenshots/exercise_demo.png)
![Object Interaction](Screenshots/object_interaction.png)

---

## Try it

**From source:**

1. Clone the repo.
2. Open it in Unity 2022. The exact version is in `ProjectSettings/ProjectVersion.txt`.
3. Switch the build platform to Windows and enable the Oculus/OpenXR plug-in.
4. Plug in your Quest and hit Build and Run.

---

## Notes

- Serenium also has a research paper. It covers the wider platform and an AI model I trained, and this VR module is part of that system.
- I wrote all the code and set up all the scenes and interactions myself, with no AI involved. A few assets (some 3D models and audio) came from free asset websites, and they belong to their original creators.
- Made for learning and portfolio purposes.

---

## Contact

**Kushwaha Rajat Kamalakant**

Email: rajatkshwh131@gmail.com
LinkedIn: https://www.linkedin.com/in/kushwaha-rajat/
Portfolio: https://rajatkush.itch.io/portfolio
