using System.Collections.Generic;

[System.Serializable]
public class Question
{
    public string question;
    public string[] options;
    public int correctAnswer;
    public int level;
}

public static class QuizData
{
    public static List<Question> questions = new List<Question>()
    {
        // =========================
        // LEVEL 1 — Organizer
        // =========================

        /*new Question{level=1,question="What is the best way to organize tasks?",options=new string[]{"Ignore them","Write them down","Do random work","Wait for manager"},correctAnswer=1},
        new Question{level=1,question="Which skill helps an organizer most?",options=new string[]{"Planning","Sleeping","Gaming","Complaining"},correctAnswer=0},
        new Question{level=1,question="What should you do first in the morning at work?",options=new string[]{"Check tasks","Sleep","Watch videos","Leave office"},correctAnswer=0},
        new Question{level=1,question="A clean desk helps improve?",options=new string[]{"Focus","Confusion","Noise","Stress"},correctAnswer=0},
        new Question{level=1,question="Organizers usually create?",options=new string[]{"Schedules","Problems","Excuses","Delays"},correctAnswer=0},
        new Question{level=1,question="Time management means?",options=new string[]{"Using time wisely","Wasting time","Skipping work","Taking long breaks"},correctAnswer=0},
        new Question{level=1,question="Sticky notes are useful for?",options=new string[]{"Reminders","Gaming","Decoration only","Sleeping"},correctAnswer=0},
        new Question{level=1,question="Prioritizing tasks means?",options=new string[]{"Doing important work first","Doing easy work only","Ignoring work","Avoiding deadlines"},correctAnswer=0},
        new Question{level=1,question="An organizer should avoid?",options=new string[]{"Procrastination","Planning","Teamwork","Notes"},correctAnswer=0},
        new Question{level=1,question="Deadlines help teams?",options=new string[]{"Stay on track","Waste time","Fight more","Forget work"},correctAnswer=0},
        new Question{level=1,question="A planner is usually?",options=new string[]{"Prepared","Careless","Late","Confused"},correctAnswer=0},
        new Question{level=1,question="Folders help keep files?",options=new string[]{"Organized","Lost","Broken","Deleted"},correctAnswer=0},
        new Question{level=1,question="Calendars are used for?",options=new string[]{"Scheduling","Gaming","Sleeping","Cooking"},correctAnswer=0},
        new Question{level=1,question="An organized employee is often?",options=new string[]{"Efficient","Lazy","Unfocused","Slow"},correctAnswer=0},
        new Question{level=1,question="Checking emails regularly helps?",options=new string[]{"Communication","Confusion","Delays","Arguments"},correctAnswer=0},
        new Question{level=1,question="A checklist helps you?",options=new string[]{"Track progress","Forget tasks","Delay work","Avoid meetings"},correctAnswer=0},
        new Question{level=1,question="Good organization reduces?",options=new string[]{"Stress","Productivity","Focus","Success"},correctAnswer=0},
        new Question{level=1,question="Keeping files labeled helps?",options=new string[]{"Find them quickly","Lose them","Delete them","Hide them"},correctAnswer=0},
        new Question{level=1,question="A workspace should be?",options=new string[]{"Neat","Messy","Dark","Broken"},correctAnswer=0},
        new Question{level=1,question="Preparation before meetings is?",options=new string[]{"Important","Useless","Funny","Optional always"},correctAnswer=0},
        new Question{level=1,question="Task grouping improves?",options=new string[]{"Efficiency","Confusion","Delays","Stress"},correctAnswer=0},
        new Question{level=1,question="Setting goals helps?",options=new string[]{"Stay focused","Waste time","Miss deadlines","Forget work"},correctAnswer=0},
        new Question{level=1,question="Reminders help prevent?",options=new string[]{"Missed tasks","Planning","Focus","Teamwork"},correctAnswer=0},
        new Question{level=1,question="What tool helps manage time?",options=new string[]{"Calendar","Hammer","Television","Speaker"},correctAnswer=0},
        new Question{level=1,question="Good organization improves?",options=new string[]{"Productivity","Confusion","Mistakes","Stress"},correctAnswer=0},
        new Question{level=1,question="Organized people often meet?",options=new string[]{"Deadlines","Problems","Arguments","Failures"},correctAnswer=0},
        new Question{level=1,question="A planner should be updated?",options=new string[]{"Regularly","Never","Yearly only","Randomly"},correctAnswer=0},
        new Question{level=1,question="Preparation helps avoid?",options=new string[]{"Last-minute stress","Success","Planning","Teamwork"},correctAnswer=0},
        new Question{level=1,question="Good notes improve?",options=new string[]{"Memory","Confusion","Stress","Mistakes"},correctAnswer=0},
        new Question{level=1,question="The first step to organization is?",options=new string[]{"Planning","Ignoring","Complaining","Guessing"},correctAnswer=0},*/
        new Question
{
    level = 1,
    question = "What does BIOS stand for?",
    options = new string[]
    {
        "Basic Internal Operating System",
        "Basic Input/Output System",
        "Binary Input Operating Software",
        "Basic Integrated Output System"
    },
    correctAnswer = 1
},

new Question
{
    level = 1,
    question = "What is the primary purpose of the BIOS?",
    options = new string[]
    {
        "Manage files",
        "Initialize hardware and start the operating system",
        "Connect to the internet",
        "Install applications"
    },
    correctAnswer = 1
},

new Question
{
    level = 1,
    question = "BIOS is best described as:",
    options = new string[]
    {
        "RAM",
        "Hard drive software",
        "Firmware",
        "An operating system"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "Where is BIOS firmware stored?",
    options = new string[]
    {
        "RAM",
        "Hard drive",
        "CPU Cache",
        "ROM/Flash memory chip"
    },
    correctAnswer = 3
},

new Question
{
    level = 1,
    question = "What does POST stand for?",
    options = new string[]
    {
        "Power Operating System Test",
        "Power-On Self-Test",
        "Peripheral Operating System Test",
        "Program Operating Startup Test"
    },
    correctAnswer = 1
},

new Question
{
    level = 1,
    question = "What is the purpose of POST?",
    options = new string[]
    {
        "Install Windows",
        "Verify hardware is functioning before the operating system loads",
        "Format the hard drive",
        "Configure network settings"
    },
    correctAnswer = 1
},

new Question
{
    level = 1,
    question = "Which component stores BIOS configuration settings?",
    options = new string[]
    {
        "RAM",
        "CPU Cache",
        "CMOS",
        "SSD"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "What powers the CMOS memory when the computer is turned off?",
    options = new string[]
    {
        "Power supply",
        "CPU",
        "CMOS battery",
        "RAM"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "A failed CMOS battery commonly causes which issue?",
    options = new string[]
    {
        "Hard drive failure",
        "Loss of BIOS settings and system date/time",
        "Burned CPU",
        "Damaged RAM"
    },
    correctAnswer = 1
},

new Question
{
    level = 1,
    question = "Which BIOS menu is typically used to change the boot order?",
    options = new string[]
    {
        "Main",
        "Security",
        "Exit",
        "Boot"
    },
    correctAnswer = 3
},

new Question
{
    level = 1,
    question = "Which BIOS menu is commonly used to configure passwords?",
    options = new string[]
    {
        "Main",
        "Boot",
        "Security",
        "Power"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "Before updating the BIOS, what should a technician do first?",
    options = new string[]
    {
        "Remove the RAM",
        "Read the manufacturer's instructions",
        "Format the hard drive",
        "Replace the CMOS battery"
    },
    correctAnswer = 1
},

new Question
{
    level = 1,
    question = "Why should power never be interrupted during a BIOS update?",
    options = new string[]
    {
        "Windows will uninstall",
        "The motherboard firmware may become corrupted",
        "RAM will be erased",
        "The CPU will overheat"
    },
    correctAnswer = 1
},

new Question
{
    level = 1,
    question = "Updating BIOS firmware is commonly called:",
    options = new string[]
    {
        "Formatting",
        "Partitioning",
        "Imaging",
        "Flashing the BIOS"
    },
    correctAnswer = 3
},

new Question
{
    level = 1,
    question = "Which key is commonly used to enter BIOS Setup on many computers?",
    options = new string[]
    {
        "Spacebar",
        "Ctrl",
        "F2",
        "Tab"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "Another common key used to access BIOS Setup is:",
    options = new string[]
    {
        "End",
        "Delete",
        "Shift",
        "Home"
    },
    correctAnswer = 1
},

new Question
{
    level = 1,
    question = "What is firmware?",
    options = new string[]
    {
        "Software stored only on a hard drive",
        "Software permanently stored on hardware that controls device functions",
        "Temporary memory",
        "An application program"
    },
    correctAnswer = 1
},

new Question
{
    level = 1,
    question = "Which component performs most mathematical calculations in a computer?",
    options = new string[]
    {
        "RAM",
        "Motherboard",
        "CPU",
        "Hard Drive"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "CPU stands for:",
    options = new string[]
    {
        "Central Program Unit",
        "Central Processing Utility",
        "Central Processing Unit",
        "Computer Processing Unit"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "Which component temporarily stores data currently being used by the CPU?",
    options = new string[]
    {
        "SSD",
        "Hard Drive",
        "RAM",
        "CMOS"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "RAM is classified as what type of memory?",
    options = new string[]
    {
        "Permanent",
        "Read-only",
        "Volatile",
        "Optical"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "Which type of memory loses its contents when power is removed?",
    options = new string[]
    {
        "ROM",
        "SSD",
        "RAM",
        "Flash BIOS"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "What is the primary purpose of cache memory?",
    options = new string[]
    {
        "Long-term storage",
        "Increase CPU processing speed by storing frequently accessed data",
        "Store BIOS settings",
        "Increase hard drive capacity"
    },
    correctAnswer = 1
},

new Question
{
    level = 1,
    question = "Which computer component connects the CPU, RAM, storage devices, and expansion cards?",
    options = new string[]
    {
        "Power Supply",
        "Hard Drive",
        "Motherboard",
        "Heat Sink"
    },
    correctAnswer = 2
},

new Question
{
    level = 1,
    question = "What is the primary purpose of a motherboard?",
    options = new string[]
    {
        "Store files",
        "Generate electrical power",
        "Allow all computer components to communicate with each other",
        "Cool the CPU"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which component is considered the \"brain\" of the computer?",
    options = new string[]
    {
        "RAM",
        "Motherboard",
        "CPU",
        "Hard Drive"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What is the primary function of the CPU?",
    options = new string[]
    {
        "Store files",
        "Execute instructions and process data",
        "Supply electrical power",
        "Display graphics"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which CPU specification indicates how many instructions it can process simultaneously?",
    options = new string[]
    {
        "Clock speed",
        "Cache size",
        "Number of cores",
        "Bus speed"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What is the purpose of the CPU clock speed?",
    options = new string[]
    {
        "Determines storage capacity",
        "Measures how many cycles the processor performs per second",
        "Controls RAM size",
        "Determines monitor resolution"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "CPU clock speed is commonly measured in:",
    options = new string[]
    {
        "MB",
        "RPM",
        "GHz",
        "DPI"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which memory is built directly into or very close to the CPU for the fastest access?",
    options = new string[]
    {
        "RAM",
        "ROM",
        "Cache Memory",
        "Hard Drive"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which cache level is generally the fastest?",
    options = new string[]
    {
        "L3 Cache",
        "L2 Cache",
        "L1 Cache",
        "Virtual Memory"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What is the primary purpose of cache memory?",
    options = new string[]
    {
        "Increase storage capacity",
        "Reduce the time needed to access frequently used data",
        "Replace RAM",
        "Store BIOS settings"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "What is a CPU register?",
    options = new string[]
    {
        "A storage drive",
        "A small, high-speed storage location inside the processor",
        "A motherboard connector",
        "A cooling component"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which component provides communication pathways between hardware devices?",
    options = new string[]
    {
        "Hard Drive",
        "Motherboard",
        "Monitor",
        "Power Supply"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "The chipset on a motherboard primarily:",
    options = new string[]
    {
        "Stores files",
        "Manages communication between major hardware components",
        "Powers the computer",
        "Cools the processor"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which motherboard form factor is commonly used in desktop computers?",
    options = new string[]
    {
        "MicroSD",
        "ATX",
        "DIMM",
        "SATA"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which motherboard form factor is smaller than a standard ATX board?",
    options = new string[]
    {
        "EISA",
        "Micro-ATX",
        "PCI",
        "AGP"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "What is the purpose of an expansion slot?",
    options = new string[]
    {
        "Store BIOS settings",
        "Allow installation of additional hardware cards",
        "Connect a monitor",
        "Increase processor speed"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which expansion slot is the current standard for modern graphics cards?",
    options = new string[]
    {
        "ISA",
        "PCI",
        "AGP",
        "PCI Express (PCIe)"
    },
    correctAnswer = 3
},
new Question
{
    level = 1,
    question = "Which expansion slot was commonly used for older video cards before PCIe?",
    options = new string[]
    {
        "PCI",
        "ISA",
        "AGP",
        "Mini PCI"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which expansion card improves a computer's graphics performance?",
    options = new string[]
    {
        "Sound Card",
        "Network Card",
        "Modem Card",
        "Video Card (GPU)"
    },
    correctAnswer = 3
},
new Question
{
    level = 1,
    question = "Which expansion card allows a computer to connect to a wired network?",
    options = new string[]
    {
        "Graphics Card",
        "Sound Card",
        "Network Interface Card (NIC)",
        "Capture Card"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which expansion card provides audio input and output capabilities?",
    options = new string[]
    {
        "RAID Controller",
        "Sound Card",
        "Video Card",
        "Wireless Adapter"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which connector is commonly used for modern solid-state drives and hard drives?",
    options = new string[]
    {
        "IDE",
        "SCSI",
        "SATA",
        "PS/2"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "SATA stands for:",
    options = new string[]
    {
        "System Advanced Technology Access",
        "Serial Advanced Technology Attachment",
        "Standard Access Transfer Adapter",
        "Storage Array Technology Adapter"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Compared to IDE, SATA cables are generally:",
    options = new string[]
    {
        "Wider and slower",
        "Smaller, faster, and improve airflow",
        "Longer and heavier",
        "Used only for optical drives"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which storage device contains no moving mechanical parts?",
    options = new string[]
    {
        "HDD",
        "DVD",
        "Blu-ray Disc",
        "SSD"
    },
    correctAnswer = 3
},
new Question
{
    level = 1,
    question = "Which storage device typically provides the fastest boot times?",
    options = new string[]
    {
        "Floppy Disk",
        "HDD",
        "Optical Drive",
        "Solid-State Drive (SSD)"
    },
    correctAnswer = 3
},
new Question
{
    level = 1,
    question = "What is the primary advantage of an SSD over a traditional HDD?",
    options = new string[]
    {
        "Lower storage capacity",
        "Uses magnetic platters",
        "Faster performance and greater durability due to no moving parts",
        "Requires more power"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What does HDD stand for?",
    options = new string[]
    {
        "High Data Drive",
        "Hard Disk Drive",
        "Hardware Data Disk",
        "High Density Drive"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which component inside an HDD stores data magnetically?",
    options = new string[]
    {
        "Memory Chips",
        "Platters",
        "Heat Sink",
        "CPU Core"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which HDD component reads and writes data?",
    options = new string[]
    {
        "Spindle",
        "Power Connector",
        "Read/Write Head",
        "Heat Sink"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What is the purpose of the spindle in a hard disk drive?",
    options = new string[]
    {
        "Cool the drive",
        "Spin the platters",
        "Store data",
        "Supply power"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which storage interface was commonly used before SATA?",
    options = new string[]
    {
        "PCIe",
        "NVMe",
        "IDE (PATA)",
        "USB"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "IDE is also known as:",
    options = new string[]
    {
        "SATA",
        "SCSI",
        "PATA (Parallel ATA)",
        "NVMe"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which storage interface is commonly used in enterprise servers?",
    options = new string[]
    {
        "USB",
        "SATA",
        "SCSI",
        "PS/2"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What is RAID primarily used for?",
    options = new string[]
    {
        "Increasing monitor resolution",
        "Improving storage performance and/or redundancy",
        "Increasing CPU speed",
        "Updating BIOS"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which RAID level provides data redundancy through mirroring?",
    options = new string[]
    {
        "RAID 0",
        "RAID 1",
        "RAID 5",
        "RAID 10"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which RAID level improves speed but provides no fault tolerance?",
    options = new string[]
    {
        "RAID 0",
        "RAID 1",
        "RAID 5",
        "RAID 6"
    },
    correctAnswer = 0
},
new Question
{
    level = 1,
    question = "What is the primary purpose of partitioning a hard drive?",
    options = new string[]
    {
        "Increase RAM",
        "Divide a physical drive into logical sections",
        "Speed up the CPU",
        "Update BIOS"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "What is formatting a drive?",
    options = new string[]
    {
        "Deleting the BIOS",
        "Preparing a partition with a file system for storing data",
        "Installing Windows",
        "Compressing files"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which file system is commonly used by modern Windows operating systems?",
    options = new string[]
    {
        "FAT12",
        "FAT16",
        "FAT32",
        "NTFS"
    },
    correctAnswer = 3
},
new Question
{
    level = 1,
    question = "Which file system supports file permissions and encryption?",
    options = new string[]
    {
        "FAT32",
        "exFAT",
        "NTFS",
        "EXT2"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which optical media typically stores the most data?",
    options = new string[]
    {
        "CD",
        "DVD",
        "Blu-ray Disc",
        "Floppy Disk"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Approximately how much data can a standard CD store?",
    options = new string[]
    {
        "128 MB",
        "700 MB",
        "4.7 GB",
        "25 GB"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Approximately how much data can a single-layer DVD store?",
    options = new string[]
    {
        "700 MB",
        "2 GB",
        "4.7 GB",
        "25 GB"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Approximately how much data can a single-layer Blu-ray Disc store?",
    options = new string[]
    {
        "4.7 GB",
        "8.5 GB",
        "25 GB",
        "50 GB"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which optical drive can read CDs, DVDs, and Blu-ray discs?",
    options = new string[]
    {
        "CD-ROM",
        "DVD-ROM",
        "Blu-ray Drive",
        "Zip Drive"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which type of memory is permanent and retains data without power?",
    options = new string[]
    {
        "RAM",
        "Cache",
        "ROM",
        "Virtual Memory"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "ROM stands for:",
    options = new string[]
    {
        "Read Operating Memory",
        "Read Only Memory",
        "Random Output Memory",
        "Read Optical Memory"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which type of memory is considered volatile?",
    options = new string[]
    {
        "ROM",
        "Flash Memory",
        "SSD",
        "RAM"
    },
    correctAnswer = 3
},
new Question
{
    level = 1,
    question = "Which type of memory is non-volatile?",
    options = new string[]
    {
        "RAM",
        "Cache",
        "ROM",
        "Registers"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Virtual memory primarily uses which device when RAM becomes insufficient?",
    options = new string[]
    {
        "CPU Cache",
        "Motherboard",
        "Hard Drive or SSD",
        "BIOS Chip"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What is the primary purpose of virtual memory?",
    options = new string[]
    {
        "Replace the CPU",
        "Allow the operating system to use storage as additional memory when RAM is low",
        "Increase monitor resolution",
        "Improve internet speed"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "What does DIMM stand for?",
    options = new string[]
    {
        "Dual Integrated Memory Module",
        "Dual Inline Memory Module",
        "Dynamic Inline Memory Module",
        "Digital Inline Memory Module"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which memory module is primarily used in desktop computers?",
    options = new string[]
    {
        "SO-DIMM",
        "MicroDIMM",
        "DIMM",
        "SIMM"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which memory module is commonly used in laptops?",
    options = new string[]
    {
        "DIMM",
        "ECC DIMM",
        "SO-DIMM",
        "PCIe DIMM"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What does SO-DIMM stand for?",
    options = new string[]
    {
        "Standard Output DIMM",
        "Small Outline Dual Inline Memory Module",
        "Serial Output DIMM",
        "Single Output DIMM"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "What is the primary benefit of ECC memory?",
    options = new string[]
    {
        "Faster boot times",
        "Larger storage capacity",
        "Detects and corrects memory errors",
        "Increases CPU speed"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "ECC memory is most commonly found in:",
    options = new string[]
    {
        "Gaming consoles",
        "Home desktop PCs",
        "Servers and workstations",
        "Printers"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which memory technology transfers data on both the rising and falling edge of the clock cycle?",
    options = new string[]
    {
        "SDRAM",
        "SRAM",
        "DDR SDRAM",
        "ROM"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "DDR stands for:",
    options = new string[]
    {
        "Digital Data RAM",
        "Direct Data Rate",
        "Double Data Rate",
        "Dual Data Register"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which DDR generation generally provides the highest performance?",
    options = new string[]
    {
        "DDR2",
        "DDR3",
        "DDR4",
        "DDR5"
    },
    correctAnswer = 3
},
new Question
{
    level = 1,
    question = "Which memory specification must match the motherboard before installation?",
    options = new string[]
    {
        "Screen resolution",
        "Memory type and speed supported by the motherboard",
        "Printer model",
        "Operating system edition"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "What is the purpose of a heat sink?",
    options = new string[]
    {
        "Store electrical energy",
        "Dissipate heat from electronic components",
        "Increase RAM speed",
        "Supply power to the motherboard"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which cooling device actively moves air through the computer case?",
    options = new string[]
    {
        "Thermal Paste",
        "Heat Sink",
        "Cooling Fan",
        "CMOS Battery"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Thermal paste is applied to:",
    options = new string[]
    {
        "RAM modules",
        "Hard drives",
        "The CPU and heat sink",
        "Power supply cables"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What is the purpose of thermal paste?",
    options = new string[]
    {
        "Increase processor speed",
        "Improve heat transfer between the CPU and heat sink",
        "Prevent electrical shorts",
        "Lubricate cooling fans"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "A computer repeatedly shuts down due to overheating. Which component should be inspected first?",
    options = new string[]
    {
        "CMOS Battery",
        "DVD Drive",
        "CPU Cooling System",
        "Sound Card"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which device converts AC power from the wall outlet into DC power used by the computer?",
    options = new string[]
    {
        "UPS",
        "Voltage Regulator",
        "Power Supply Unit (PSU)",
        "Motherboard"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "PSU stands for:",
    options = new string[]
    {
        "Primary System Unit",
        "Power Supply Unit",
        "Power Storage Utility",
        "Protected Supply Unit"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which motherboard connector supplies power directly to the CPU?",
    options = new string[]
    {
        "SATA Power",
        "Molex",
        "4-pin or 8-pin CPU Power Connector",
        "USB Header"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which connector is the primary power connection for most ATX motherboards?",
    options = new string[]
    {
        "Molex",
        "SATA",
        "24-pin ATX Connector",
        "PCIe x16"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What is the primary purpose of a UPS?",
    options = new string[]
    {
        "Increase CPU speed",
        "Provide temporary battery backup during power loss",
        "Improve internet speed",
        "Increase storage capacity"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "What does UPS stand for?",
    options = new string[]
    {
        "Universal Power System",
        "Uninterruptible Power Supply",
        "Unified Power Source",
        "Universal Protection System"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "What is the main purpose of a surge protector?",
    options = new string[]
    {
        "Provide battery backup",
        "Protect electronic equipment from voltage spikes",
        "Increase power output",
        "Improve cooling"
    },
    correctAnswer = 1
},
new Question
{
    level = 1,
    question = "Which device continues supplying power after an electrical outage?",
    options = new string[]
    {
        "Surge Protector",
        "Power Strip",
        "UPS",
        "Voltage Tester"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "Which safety precaution should always be taken before working inside a computer?",
    options = new string[]
    {
        "Remove the monitor cable only",
        "Leave the system powered on",
        "Disconnect power and follow ESD precautions",
        "Remove the hard drive first"
    },
    correctAnswer = 2
},
new Question
{
    level = 1,
    question = "What does ESD stand for?",
    options = new string[]
    {
        "Electrical System Device",
        "External Storage Drive",
        "Electrostatic Discharge",
        "Electronic System Distribution"
    },
    correctAnswer = 2
},

        // =========================
        // LEVEL 2 — Closer
        // =========================

        /*new Question{level=2,question="A closer mainly focuses on?",options=new string[]{"Finishing deals","Watching TV","Taking breaks","Ignoring clients"},correctAnswer=0},
        new Question{level=2,question="Confidence helps in sales because?",options=new string[]{"Builds trust","Scares clients","Wastes time","Creates confusion"},correctAnswer=0},
        new Question{level=2,question="A good closer listens to?",options=new string[]{"Customers","Rumors","Music only","Nobody"},correctAnswer=0},
        new Question{level=2,question="Closing a deal means?",options=new string[]{"Finalizing agreement","Ending friendship","Canceling work","Ignoring customer"},correctAnswer=0},
        new Question{level=2,question="What improves sales success?",options=new string[]{"Communication","Sleeping","Avoiding people","Complaining"},correctAnswer=0},
        new Question{level=2,question="Customers value?",options=new string[]{"Honesty","Lies","Rudeness","Ignoring"},correctAnswer=0},
        new Question{level=2,question="A sales pitch should be?",options=new string[]{"Clear","Confusing","Boring","Silent"},correctAnswer=0},
        new Question{level=2,question="Handling objections requires?",options=new string[]{"Patience","Anger","Fear","Avoidance"},correctAnswer=0},
        new Question{level=2,question="Following up with clients is?",options=new string[]{"Important","Pointless","Funny","Risky"},correctAnswer=0},
        new Question{level=2,question="Successful closers build?",options=new string[]{"Relationships","Arguments","Confusion","Excuses"},correctAnswer=0},
        new Question{level=2,question="Sales success often depends on?",options=new string[]{"Trust","Luck only","Speed only","Silence"},correctAnswer=0},
        new Question{level=2,question="Listening carefully helps understand?",options=new string[]{"Customer needs","Office gossip","Music","Weather"},correctAnswer=0},
        new Question{level=2,question="Negotiation skills help?",options=new string[]{"Reach agreements","Cause fights","Waste time","Lose clients"},correctAnswer=0},
        new Question{level=2,question="A closer should stay?",options=new string[]{"Professional","Rude","Lazy","Aggressive"},correctAnswer=0},
        new Question{level=2,question="Body language affects?",options=new string[]{"Customer impression","Computer speed","Office lights","Printer ink"},correctAnswer=0},
        new Question{level=2,question="Good salespeople understand?",options=new string[]{"Products","Nothing","Random facts","Movies"},correctAnswer=0},
        new Question{level=2,question="Clients appreciate?",options=new string[]{"Quick responses","Ignoring","Delays","Excuses"},correctAnswer=0},
        new Question{level=2,question="Closing requires?",options=new string[]{"Confidence","Fear","Silence","Confusion"},correctAnswer=0},
        new Question{level=2,question="A successful deal benefits?",options=new string[]{"Both sides","Nobody","Only seller","Only buyer"},correctAnswer=0},
        new Question{level=2,question="Persistence in sales is?",options=new string[]{"Useful","Bad always","Pointless","Risky"},correctAnswer=0},
        new Question{level=2,question="Professionalism builds?",options=new string[]{"Trust","Confusion","Problems","Fear"},correctAnswer=0},
        new Question{level=2,question="Sales targets help?",options=new string[]{"Measure performance","Reduce focus","Cause confusion","Waste time"},correctAnswer=0},
        new Question{level=2,question="Good communication prevents?",options=new string[]{"Misunderstanding","Success","Planning","Focus"},correctAnswer=0},
        new Question{level=2,question="Asking questions helps?",options=new string[]{"Understand clients","Waste time","Confuse customers","Avoid work"},correctAnswer=0},
        new Question{level=2,question="A closer should stay motivated?",options=new string[]{"Even after rejection","Only when winning","Never","Sometimes"},correctAnswer=0},
        new Question{level=2,question="Trust is earned through?",options=new string[]{"Consistency","Lies","Ignoring","Excuses"},correctAnswer=0},
        new Question{level=2,question="Customers prefer salespeople who are?",options=new string[]{"Helpful","Rude","Aggressive","Silent"},correctAnswer=0},
        new Question{level=2,question="Understanding products helps?",options=new string[]{"Answer questions","Waste time","Create confusion","Lose sales"},correctAnswer=0},
        new Question{level=2,question="Sales meetings should be?",options=new string[]{"Prepared","Random","Silent","Unplanned"},correctAnswer=0},
        new Question{level=2,question="Closing a sale creates?",options=new string[]{"Business growth","Confusion","Office noise","Problems"},correctAnswer=0},*/
        new Question
{
    level = 2,
    question = "Which type of life insurance provides coverage for a specified period?",
    options = new string[]
    {
        "Whole Life",
        "Universal Life",
        "Term Life",
        "Variable Life"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which type of life insurance accumulates cash value?",
    options = new string[]
    {
        "Term Life",
        "Whole Life",
        "Credit Life",
        "Decreasing Term"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is the primary purpose of life insurance?",
    options = new string[]
    {
        "Build retirement income",
        "Pay investment dividends",
        "Provide financial protection for beneficiaries",
        "Eliminate taxes"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which type of term insurance has a death benefit that decreases over time?",
    options = new string[]
    {
        "Level Term",
        "Renewable Term",
        "Convertible Term",
        "Decreasing Term"
    },
    correctAnswer = 3
},

new Question
{
    level = 2,
    question = "Which type of term insurance maintains the same death benefit throughout the policy period?",
    options = new string[]
    {
        "Increasing Term",
        "Level Term",
        "Decreasing Term",
        "Credit Life"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Who evaluates an applicant's insurability before a policy is issued?",
    options = new string[]
    {
        "Agent",
        "Beneficiary",
        "Underwriter",
        "Policyowner"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which underwriting classification represents the lowest insurance risk?",
    options = new string[]
    {
        "Standard Risk",
        "Preferred Risk",
        "Substandard Risk",
        "Declined Risk"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which underwriting classification represents an average insurable risk?",
    options = new string[]
    {
        "Preferred Risk",
        "Standard Risk",
        "Substandard Risk",
        "Declined Risk"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which underwriting classification generally pays the highest premium?",
    options = new string[]
    {
        "Preferred Risk",
        "Standard Risk",
        "Substandard Risk",
        "Juvenile Risk"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "What is the purpose of the Medical Information Bureau (MIB)?",
    options = new string[]
    {
        "Process claims",
        "Verify beneficiary information",
        "Share underwriting medical information among insurers",
        "Issue licenses"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which report helps an insurer evaluate an applicant's lifestyle and financial background?",
    options = new string[]
    {
        "Death Certificate",
        "Consumer Report",
        "Policy Summary",
        "Dividend Report"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which factor has the greatest impact on life insurance premiums?",
    options = new string[]
    {
        "Hair color",
        "Risk classification",
        "Marital status",
        "Zip code"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which type of policy is commonly used to protect a home mortgage?",
    options = new string[]
    {
        "Whole Life",
        "Universal Life",
        "Variable Life",
        "Decreasing Term"
    },
    correctAnswer = 3
},

new Question
{
    level = 2,
    question = "In a level term policy, what generally remains the same during the guaranteed period?",
    options = new string[]
    {
        "Cash Value",
        "Death Benefit and Premium",
        "Dividend Amount",
        "Loan Interest"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What does a renewable term policy allow the insured to do?",
    options = new string[]
    {
        "Increase cash value",
        "Renew coverage without proving insurability",
        "Borrow against the policy",
        "Skip premium payments"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is the primary advantage of a convertible term policy?",
    options = new string[]
    {
        "Lower premiums forever",
        "Convert to permanent insurance without evidence of insurability",
        "Immediate cash value",
        "Guaranteed dividends"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which permanent life insurance policy offers guaranteed cash value and fixed premiums?",
    options = new string[]
    {
        "Universal Life",
        "Variable Life",
        "Whole Life",
        "Term Life"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Cash value is a feature of which type of life insurance?",
    options = new string[]
    {
        "Term Life",
        "Permanent Life",
        "Credit Life",
        "Mortgage Insurance"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is a policy loan?",
    options = new string[]
    {
        "A loan from a bank",
        "A loan against the policy's cash value",
        "A loan from the beneficiary",
        "A government loan"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "If a policy loan remains unpaid at death, what happens?",
    options = new string[]
    {
        "The insurer forgives the loan",
        "The beneficiary pays the insurer separately",
        "The unpaid loan is deducted from the death benefit",
        "The policy doubles in value"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which type of life insurance requires both an insurance license and a securities license to sell?",
    options = new string[]
    {
        "Whole Life",
        "Universal Life",
        "Variable Life",
        "Term Life"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Universal Life insurance is best known for offering what feature?",
    options = new string[]
    {
        "Fixed dividends",
        "Flexible premiums",
        "Guaranteed stock returns",
        "No underwriting"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "In Variable Life insurance, policy values are invested in what?",
    options = new string[]
    {
        "General Account",
        "Savings Account",
        "Separate Accounts",
        "Treasury Bonds"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which life insurance policy generally has the lowest initial premium?",
    options = new string[]
    {
        "Whole Life",
        "Universal Life",
        "Variable Life",
        "Term Life"
    },
    correctAnswer = 3
},

new Question
{
    level = 2,
    question = "Who has the legal right to change beneficiaries or assign ownership of a life insurance policy?",
    options = new string[]
    {
        "The Insured",
        "The Beneficiary",
        "The Policyowner",
        "The Underwriter"
    },
    correctAnswer = 2
},
new Question
{
    level = 2,
    question = "What is the purpose of the grace period provision?",
    options = new string[]
    {
        "Increase the death benefit",
        "Allow late premium payment without immediate lapse",
        "Build cash value",
        "Change the beneficiary"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "If an insured dies during the grace period, what generally happens?",
    options = new string[]
    {
        "The claim is denied",
        "The policy restarts",
        "The death benefit is paid minus any premium due",
        "The beneficiary receives only the cash value"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "What is the primary purpose of the reinstatement provision?",
    options = new string[]
    {
        "Increase the death benefit",
        "Restore a lapsed policy if requirements are met",
        "Reduce premiums",
        "Convert term to whole life"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which document contains all contractual agreements between the insurer and policyowner?",
    options = new string[]
    {
        "Buyer's Guide",
        "Illustration",
        "Entire Contract",
        "Conditional Receipt"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Who has the right to change the beneficiary of a revocable policy?",
    options = new string[]
    {
        "Beneficiary",
        "Underwriter",
        "Policyowner",
        "Producer"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which beneficiary designation cannot be changed without the beneficiary's consent?",
    options = new string[]
    {
        "Primary",
        "Contingent",
        "Revocable",
        "Irrevocable"
    },
    correctAnswer = 3
},

new Question
{
    level = 2,
    question = "A contingent beneficiary receives the death benefit when what occurs?",
    options = new string[]
    {
        "Premiums increase",
        "The primary beneficiary cannot receive the proceeds",
        "Cash value exceeds premiums",
        "The policy is surrendered"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is an absolute assignment?",
    options = new string[]
    {
        "Temporary transfer of policy rights",
        "Permanent transfer of all ownership rights",
        "Transfer of only the death benefit",
        "Assignment to a beneficiary only"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which assignment is commonly used to secure a loan?",
    options = new string[]
    {
        "Revocable Assignment",
        "Irrevocable Assignment",
        "Collateral Assignment",
        "Beneficiary Assignment"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "What is the purpose of a spendthrift clause?",
    options = new string[]
    {
        "Increase policy loans",
        "Protect policy proceeds from the beneficiary's creditors",
        "Reduce premium payments",
        "Increase dividends"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which settlement option pays only the interest earned while preserving the principal?",
    options = new string[]
    {
        "Fixed Amount",
        "Life Income",
        "Interest Only",
        "Fixed Period"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which settlement option guarantees payments for the beneficiary's entire lifetime?",
    options = new string[]
    {
        "Interest Only",
        "Fixed Amount",
        "Life Income",
        "Lump Sum"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which settlement option pays equal installments until both principal and interest are exhausted?",
    options = new string[]
    {
        "Fixed Period",
        "Fixed Amount",
        "Interest Only",
        "Cash Option"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which rider waives premium payments if the insured becomes totally disabled?",
    options = new string[]
    {
        "Accidental Death Rider",
        "Guaranteed Insurability Rider",
        "Waiver of Premium Rider",
        "Family Rider"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which rider allows the insured to purchase additional insurance without proving insurability?",
    options = new string[]
    {
        "Cost of Living Rider",
        "Guaranteed Insurability Rider",
        "Payor Rider",
        "Accidental Death Rider"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which rider provides an additional benefit if death results from an accident?",
    options = new string[]
    {
        "Disability Income Rider",
        "Accelerated Benefit Rider",
        "Accidental Death Rider",
        "Family Rider"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which rider allows early access to part of the death benefit if the insured is terminally ill?",
    options = new string[]
    {
        "Juvenile Rider",
        "Accelerated Benefit Rider",
        "Cost of Living Rider",
        "Return of Premium Rider"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is the primary purpose of a juvenile rider?",
    options = new string[]
    {
        "Cover a spouse",
        "Cover children under the insured's policy",
        "Increase cash value",
        "Reduce premiums"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is the automatic premium loan provision designed to do?",
    options = new string[]
    {
        "Increase policy dividends",
        "Prevent policy lapse by using available cash value to pay premiums",
        "Double the death benefit",
        "Reduce underwriting requirements"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which nonforfeiture option provides paid-up term insurance using the policy's cash value?",
    options = new string[]
    {
        "Cash Surrender",
        "Reduced Paid-Up Insurance",
        "Extended Term Insurance",
        "Policy Loan"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which nonforfeiture option uses cash value to purchase a smaller fully paid permanent policy?",
    options = new string[]
    {
        "Extended Term Insurance",
        "Reduced Paid-Up Insurance",
        "Automatic Premium Loan",
        "Cash Surrender"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which dividend option purchases additional permanent insurance that also earns dividends?",
    options = new string[]
    {
        "Cash Option",
        "Paid-Up Additions",
        "Interest Option",
        "Premium Reduction"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which dividend option applies the dividend directly toward the next premium payment?",
    options = new string[]
    {
        "Paid-Up Additions",
        "Premium Reduction",
        "Interest Accumulation",
        "One-Year Term"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which type of insurer generally issues participating policies that may pay dividends?",
    options = new string[]
    {
        "Stock Insurer",
        "Mutual Insurer",
        "Reinsurer",
        "Captive Insurer"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is the primary purpose of nonforfeiture provisions?",
    options = new string[]
    {
        "Guarantee dividends",
        "Allow the policyowner to retain policy value after lapse",
        "Increase the death benefit",
        "Eliminate premium payments"
    },
    correctAnswer = 1
},
new Question
{
    level = 2,
    question = "Which dividend option leaves the dividend with the insurer to earn interest?",
    options = new string[]
    {
        "Cash Payment",
        "Premium Reduction",
        "Interest Accumulation",
        "Paid-Up Additions"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which dividend option pays the policyowner directly?",
    options = new string[]
    {
        "Cash Payment",
        "One-Year Term",
        "Interest Accumulation",
        "Reduced Premium"
    },
    correctAnswer = 0
},

new Question
{
    level = 2,
    question = "Which rider provides long-term care benefits by accelerating the death benefit?",
    options = new string[]
    {
        "Family Rider",
        "Long-Term Care Rider",
        "Juvenile Rider",
        "Payor Rider"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is the purpose of a Cost of Living Rider?",
    options = new string[]
    {
        "Reduce premiums",
        "Increase benefits to help offset inflation",
        "Increase cash value only",
        "Waive premiums"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which provision gives the policyowner time to review a newly delivered policy and return it for a full refund?",
    options = new string[]
    {
        "Grace Period",
        "Free Look Period",
        "Reinstatement",
        "Contestability Period"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "During the free look period, what may the policyowner do?",
    options = new string[]
    {
        "Borrow against the policy",
        "Return the policy for a full refund",
        "Change the insured",
        "Increase the face amount automatically"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is the contestability period designed to protect against?",
    options = new string[]
    {
        "Late premium payments",
        "Material misrepresentation in the application",
        "Policy loans",
        "Dividend payments"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "After the contestability period expires, an insurer generally cannot void a policy because of what?",
    options = new string[]
    {
        "Policy loans",
        "Material misrepresentation, except fraud",
        "Beneficiary changes",
        "Missed premium notices"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which clause states that the application and policy together form the entire contract?",
    options = new string[]
    {
        "Ownership Clause",
        "Entire Contract Clause",
        "Assignment Clause",
        "Consideration Clause"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is consideration from the applicant's perspective?",
    options = new string[]
    {
        "Payment of the initial premium and truthful statements on the application",
        "Naming a beneficiary",
        "Receiving the policy",
        "Completing a medical exam"
    },
    correctAnswer = 0
},

new Question
{
    level = 2,
    question = "What is insurable interest required to prevent?",
    options = new string[]
    {
        "High premiums",
        "Wagering on another person's life",
        "Policy loans",
        "Dividend payments"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "When must insurable interest exist in a life insurance policy?",
    options = new string[]
    {
        "At policy issue",
        "At the insured's death",
        "Every policy anniversary",
        "At surrender"
    },
    correctAnswer = 0
},

new Question
{
    level = 2,
    question = "Which party must have insurable interest in the insured at the time of application?",
    options = new string[]
    {
        "The Beneficiary",
        "The Policyowner",
        "The Insurer",
        "The Agent"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is a representation on a life insurance application?",
    options = new string[]
    {
        "A guaranteed promise",
        "A statement believed to be true to the applicant's knowledge",
        "A policy loan",
        "A beneficiary designation"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Concealment occurs when an applicant does what?",
    options = new string[]
    {
        "Pays premiums late",
        "Intentionally withholds material information",
        "Changes beneficiaries",
        "Borrows from cash value"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is material misrepresentation?",
    options = new string[]
    {
        "An error that has no effect on underwriting",
        "A false statement that affects the insurer's decision",
        "A beneficiary change",
        "A premium increase"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which principle requires both the insurer and applicant to act honestly?",
    options = new string[]
    {
        "Indemnity",
        "Utmost Good Faith",
        "Contribution",
        "Subrogation"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Why is life insurance considered an aleatory contract?",
    options = new string[]
    {
        "Benefits exchanged are unequal and depend on an uncertain event",
        "Both parties contribute equally",
        "Premiums always equal benefits",
        "Cash value is guaranteed"
    },
    correctAnswer = 0
},

new Question
{
    level = 2,
    question = "Why is a life insurance policy considered a contract of adhesion?",
    options = new string[]
    {
        "Both parties negotiate every provision",
        "The insurer drafts the contract and the applicant accepts or rejects it",
        "Only agents approve policies",
        "The policy cannot be canceled"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is the primary purpose of underwriting?",
    options = new string[]
    {
        "Maximize dividends",
        "Evaluate risk before issuing coverage",
        "Collect premiums",
        "Pay claims"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which underwriting factor is generally not evaluated?",
    options = new string[]
    {
        "Health history",
        "Occupation",
        "Hobbies",
        "Favorite color"
    },
    correctAnswer = 3
},

new Question
{
    level = 2,
    question = "Which factor most directly affects mortality risk?",
    options = new string[]
    {
        "Eye color",
        "Health condition",
        "Favorite food",
        "Vehicle ownership"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which applicant generally qualifies for the lowest premium?",
    options = new string[]
    {
        "Substandard Risk",
        "Standard Risk",
        "Preferred Risk",
        "Declined Risk"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "What is the purpose of an inspection report during underwriting?",
    options = new string[]
    {
        "Determine policy dividends",
        "Verify information about the applicant's lifestyle and financial condition",
        "Calculate policy loans",
        "Select beneficiaries"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which underwriting source helps insurers identify previously reported medical conditions?",
    options = new string[]
    {
        "Better Business Bureau",
        "Medical Information Bureau (MIB)",
        "Department of Motor Vehicles",
        "Internal Revenue Service"
    },
    correctAnswer = 1
},
new Question
{
    level = 2,
    question = "Which settlement option pays the policy proceeds in one single payment?",
    options = new string[]
    {
        "Fixed Amount",
        "Interest Only",
        "Lump Sum (Cash Option)",
        "Fixed Period"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which settlement option guarantees payments for a specific number of years?",
    options = new string[]
    {
        "Fixed Period",
        "Life Income",
        "Interest Only",
        "Cash Option"
    },
    correctAnswer = 0
},

new Question
{
    level = 2,
    question = "Which life insurance policy matures when the insured reaches the policy's maturity age?",
    options = new string[]
    {
        "Decreasing Term",
        "Whole Life",
        "Credit Life",
        "Annual Renewable Term"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What happens when a whole life policy matures?",
    options = new string[]
    {
        "Premiums increase",
        "The face amount is paid to the policyowner",
        "Coverage automatically doubles",
        "The policy lapses without value"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which policy provision allows the insurer to deduct overdue premiums from the death benefit?",
    options = new string[]
    {
        "Grace Period",
        "Policy Loan Provision",
        "Premium Deduction Provision",
        "Reinstatement Clause"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which type of beneficiary has first claim to the death benefit?",
    options = new string[]
    {
        "Contingent Beneficiary",
        "Tertiary Beneficiary",
        "Primary Beneficiary",
        "Irrevocable Assignee"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "If no beneficiary survives the insured, who generally receives the policy proceeds?",
    options = new string[]
    {
        "The Agent",
        "The Insurer",
        "The Policyowner's Estate",
        "The Underwriter"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "What is the primary purpose of naming a contingent beneficiary?",
    options = new string[]
    {
        "Reduce premiums",
        "Receive benefits if the primary beneficiary cannot",
        "Increase cash value",
        "Guarantee dividends"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which ownership right allows a policyowner to borrow against the policy's cash value?",
    options = new string[]
    {
        "Assignment",
        "Policy Loan",
        "Dividend Election",
        "Settlement Option"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which ownership right allows the policyowner to transfer policy rights to another person?",
    options = new string[]
    {
        "Conversion",
        "Assignment",
        "Reinstatement",
        "Renewal"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "What is the primary purpose of a common disaster provision?",
    options = new string[]
    {
        "Increase the death benefit",
        "Determine beneficiary payment order when insured and beneficiary die together",
        "Waive premiums",
        "Prevent policy loans"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which rider is designed specifically to insure the life of a spouse?",
    options = new string[]
    {
        "Children's Rider",
        "Family Rider",
        "Spousal Rider",
        "Payor Rider"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "What is the purpose of the Payor Rider?",
    options = new string[]
    {
        "Waive premiums if the person paying premiums becomes disabled or dies",
        "Increase cash value",
        "Double the death benefit",
        "Reduce surrender charges"
    },
    correctAnswer = 0
},

new Question
{
    level = 2,
    question = "Which policy feature is guaranteed in a traditional Whole Life policy?",
    options = new string[]
    {
        "Stock market returns",
        "Guaranteed premiums and guaranteed death benefit",
        "Flexible premiums",
        "Variable investments"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which type of premium structure starts lower and increases later?",
    options = new string[]
    {
        "Level Premium",
        "Graded Premium",
        "Single Premium",
        "Limited Pay"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which Whole Life policy is fully paid after a specified number of years?",
    options = new string[]
    {
        "Adjustable Life",
        "Limited Pay Whole Life",
        "Annual Renewable Term",
        "Decreasing Term"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which Whole Life policy is funded by one large premium payment?",
    options = new string[]
    {
        "Modified Premium Whole Life",
        "Limited Pay Whole Life",
        "Single Premium Whole Life",
        "Adjustable Life"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "What is the main purpose of Adjustable Life insurance?",
    options = new string[]
    {
        "Allow changes to certain policy features over time",
        "Guarantee stock returns",
        "Eliminate underwriting",
        "Remove cash value"
    },
    correctAnswer = 0
},

new Question
{
    level = 2,
    question = "Which Universal Life feature allows the policyowner to adjust premium payments within policy limits?",
    options = new string[]
    {
        "Guaranteed Dividend Option",
        "Flexible Premium Feature",
        "Reduced Paid-Up Option",
        "Automatic Premium Loan"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "In Universal Life insurance, interest is generally credited to which account?",
    options = new string[]
    {
        "Separate Account",
        "Cash Value Account",
        "Reserve Account",
        "General Investment Pool"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which policy owner action may reduce the policy's cash value?",
    options = new string[]
    {
        "Paying premiums",
        "Taking a policy loan",
        "Naming a beneficiary",
        "Reinstating the policy"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which type of insurer is owned by its policyholders?",
    options = new string[]
    {
        "Stock Insurer",
        "Mutual Insurer",
        "Reciprocal Insurer",
        "Captive Insurer"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Stock insurance companies primarily distribute profits to whom?",
    options = new string[]
    {
        "Policyowners",
        "Beneficiaries",
        "Shareholders",
        "Agents"
    },
    correctAnswer = 2
},

new Question
{
    level = 2,
    question = "Which insurance company type is more likely to issue participating policies?",
    options = new string[]
    {
        "Stock Company",
        "Mutual Company",
        "Captive Company",
        "Reciprocal Exchange"
    },
    correctAnswer = 1
},

new Question
{
    level = 2,
    question = "Which principle forms the foundation of life insurance underwriting?",
    options = new string[]
    {
        "Eliminate all risk",
        "Classify applicants according to their level of risk",
        "Approve every applicant",
        "Charge identical premiums to everyone"
    },
    correctAnswer = 1
},

         // =========================
 // LEVEL 3 — Recruiter
 // =========================

/*new Question{level=3,question="What is a recruiter's main job?",options=new string[]{"Hire talent","Cook food","Fix computers","Drive cars"},correctAnswer=0},
new Question{level=3,question="Interviews help recruiters?",options=new string[]{"Evaluate candidates","Waste time","Create confusion","Avoid work"},correctAnswer=0},
new Question{level=3,question="A resume shows?",options=new string[]{"Experience and skills","Favorite movies","Hobbies only","Gaming score"},correctAnswer=0},
new Question{level=3,question="Recruiters look for?",options=new string[]{"Qualified candidates","Random people","Lazy workers","Troublemakers"},correctAnswer=0},
new Question{level=3,question="Good communication helps recruiters?",options=new string[]{"Connect with candidates","Sleep better","Avoid work","Waste time"},correctAnswer=0},
new Question{level=3,question="Hiring the right employee improves?",options=new string[]{"Company success","Confusion","Problems","Stress"},correctAnswer=0},
new Question{level=3,question="Recruiters should be?",options=new string[]{"Professional","Rude","Careless","Aggressive"},correctAnswer=0},
new Question{level=3,question="An interview should be?",options=new string[]{"Structured","Random","Silent","Confusing"},correctAnswer=0},
new Question{level=3,question="References help verify?",options=new string[]{"Candidate background","Favorite color","Music taste","Movies"},correctAnswer=0},
new Question{level=3,question="Recruiters often use?",options=new string[]{"Job portals","Gaming apps","Cooking books","Maps"},correctAnswer=0},
new Question{level=3,question="A strong candidate usually has?",options=new string[]{"Relevant skills","No experience","No interest","Poor attitude"},correctAnswer=0},
new Question{level=3,question="Teamwork is important because?",options=new string[]{"Employees collaborate","People fight","Work stops","Confusion increases"},correctAnswer=0},
new Question{level=3,question="Recruiters should avoid?",options=new string[]{"Bias","Professionalism","Preparation","Communication"},correctAnswer=0},
new Question{level=3,question="Job descriptions should be?",options=new string[]{"Clear","Confusing","Hidden","Incomplete"},correctAnswer=0},
new Question{level=3,question="Recruitment helps companies?",options=new string[]{"Find talent","Lose money","Reduce teamwork","Create problems"},correctAnswer=0},
new Question{level=3,question="Soft skills include?",options=new string[]{"Communication","Typing speed","Height","Shoe size"},correctAnswer=0},
new Question{level=3,question="Technical skills are?",options=new string[]{"Job-specific abilities","Cooking talent","Singing","Dancing"},correctAnswer=0},
new Question{level=3,question="Good recruiters build?",options=new string[]{"Strong teams","Confusion","Stress","Arguments"},correctAnswer=0},
new Question{level=3,question="Candidate screening helps?",options=new string[]{"Save time","Waste money","Increase confusion","Reduce focus"},correctAnswer=0},
new Question{level=3,question="Recruiters should respond to candidates?",options=new string[]{"Quickly","Never","After months","Randomly"},correctAnswer=0},
new Question{level=3,question="Interview questions should be?",options=new string[]{"Relevant","Random","Funny only","Confusing"},correctAnswer=0},
new Question{level=3,question="A positive company culture attracts?",options=new string[]{"Talent","Problems","Confusion","Arguments"},correctAnswer=0},
new Question{level=3,question="Recruitment planning improves?",options=new string[]{"Hiring process","Office noise","Confusion","Delays"},correctAnswer=0},
new Question{level=3,question="Professional emails should be?",options=new string[]{"Polite","Rude","Aggressive","Careless"},correctAnswer=0},
new Question{level=3,question="Employee retention means?",options=new string[]{"Keeping employees","Firing everyone","Avoiding interviews","Reducing teamwork"},correctAnswer=0},
new Question{level=3,question="Recruiters often coordinate with?",options=new string[]{"Managers","Drivers","Customers","Security"},correctAnswer=0},
new Question{level=3,question="A recruiter should understand?",options=new string[]{"Job requirements","Cooking","Painting","Sports"},correctAnswer=0},
new Question{level=3,question="Networking helps recruiters?",options=new string[]{"Find candidates","Waste time","Create confusion","Avoid work"},correctAnswer=0},
new Question{level=3,question="A successful recruiter is usually?",options=new string[]{"Organized","Lazy","Late","Confused"},correctAnswer=0},
new Question{level=3,question="Recruitment success improves?",options=new string[]{"Company growth","Confusion","Delays","Stress"},correctAnswer=0},*/

new Question
{
    level = 3,
    question = "What is the primary goal of sourcing candidates?",
    options = new string[]
    {
        "Build a pool of qualified talent",
        "Increase payroll",
        "Schedule interviews only",
        "Process onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is it important to understand the client's hiring needs before sourcing?",
    options = new string[]
    {
        "To match candidates accurately",
        "To reduce paperwork",
        "To skip interviews",
        "To calculate salaries"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Which recruiting approach usually produces stronger long-term results?",
    options = new string[]
    {
        "Building a continuous candidate pipeline",
        "Waiting only for applications",
        "Hiring the first applicant",
        "Posting one advertisement"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What should a recruiter review before contacting a candidate?",
    options = new string[]
    {
        "The candidate's qualifications and experience",
        "Their vacation schedule",
        "Their tax information",
        "Their credit score"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the purpose of a recruiting phone screen?",
    options = new string[]
    {
        "Determine whether the candidate should continue in the hiring process",
        "Complete onboarding",
        "Negotiate benefits",
        "Verify payroll"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters personalize their outreach messages?",
    options = new string[]
    {
        "To improve response rates and engagement",
        "To increase message length",
        "To reduce documentation",
        "To avoid follow-up"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A qualified candidate asks detailed questions about the role. What should the recruiter do?",
    options = new string[]
    {
        "Provide accurate information or obtain the correct answers",
        "Guess the answers",
        "Ignore the questions",
        "End the conversation"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is timely follow-up important in recruiting?",
    options = new string[]
    {
        "It helps maintain candidate interest",
        "It reduces compliance requirements",
        "It replaces sourcing",
        "It eliminates interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the best reason for documenting recruiter conversations?",
    options = new string[]
    {
        "To maintain accurate candidate records",
        "To increase advertising",
        "To replace interviews",
        "To reduce emails"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Which habit helps recruiters fill positions more consistently?",
    options = new string[]
    {
        "Keeping an organized recruiting workflow",
        "Waiting for candidates to apply",
        "Avoiding databases",
        "Skipping documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters continually build relationships with candidates?",
    options = new string[]
    {
        "Future opportunities may become available",
        "To reduce interviews",
        "To eliminate sourcing",
        "To avoid compliance"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the benefit of maintaining a recruiting database?",
    options = new string[]
    {
        "It allows recruiters to reconnect with qualified candidates efficiently",
        "It replaces resumes",
        "It removes credentialing",
        "It eliminates interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A candidate meets most requirements but lacks one important qualification. What should the recruiter do?",
    options = new string[]
    {
        "Clarify whether the requirement is mandatory before proceeding",
        "Submit immediately",
        "Reject automatically",
        "Ignore the missing qualification"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters compare candidates using the same evaluation criteria?",
    options = new string[]
    {
        "To make hiring decisions more consistent and objective",
        "To shorten interviews",
        "To increase applications",
        "To reduce sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the value of learning a client's business before recruiting?",
    options = new string[]
    {
        "It improves candidate-job matching",
        "It eliminates interviews",
        "It reduces documentation",
        "It replaces onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A recruiter receives multiple applications. What should be done first?",
    options = new string[]
    {
        "Review candidates against the job requirements",
        "Schedule everyone for interviews",
        "Contact everyone immediately",
        "Wait for additional applicants"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the purpose of keeping recruiting notes updated?",
    options = new string[]
    {
        "To improve future communication and decision-making",
        "To reduce payroll work",
        "To replace CRM software",
        "To eliminate sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is organization considered an important recruiting skill?",
    options = new string[]
    {
        "It improves efficiency and reduces missed follow-ups",
        "It increases salaries",
        "It replaces interviews",
        "It reduces candidate quality"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Which action best demonstrates professionalism during recruiting?",
    options = new string[]
    {
        "Responding promptly and communicating clearly",
        "Delaying responses",
        "Making assumptions",
        "Skipping documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is one advantage of active sourcing over waiting for applicants?",
    options = new string[]
    {
        "Recruiters gain access to a larger talent pool",
        "It eliminates interviews",
        "It reduces hiring standards",
        "It removes credentialing"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters verify information before presenting a candidate?",
    options = new string[]
    {
        "To ensure accuracy and build client trust",
        "To shorten resumes",
        "To increase bonuses",
        "To reduce sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What should recruiters focus on during an initial candidate conversation?",
    options = new string[]
    {
        "Qualifications, interest, and overall fit",
        "Vacation plans",
        "Payroll preferences",
        "Social media accounts"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is consistency important throughout the recruiting process?",
    options = new string[]
    {
        "It creates a reliable hiring experience for clients and candidates",
        "It eliminates compliance",
        "It reduces applications",
        "It replaces interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A candidate is interested but not ready to move today. What should the recruiter do?",
    options = new string[]
    {
        "Maintain the relationship for future opportunities",
        "Remove them permanently",
        "Ignore future contact",
        "Close the file immediately"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is one characteristic of an effective recruiter?",
    options = new string[]
    {
        "Building relationships while following a structured hiring process",
        "Hiring as quickly as possible without verification",
        "Focusing only on resumes",
        "Avoiding candidate communication"
    },
    correctAnswer = 0
},
new Question
{
    level = 3,
    question = "A recruiter has identified several qualified candidates. What should be the next step?",
    options = new string[]
    {
        "Conduct an initial screening",
        "Submit all candidates immediately",
        "Close the job opening",
        "Wait for more applicants"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters keep detailed notes after candidate conversations?",
    options = new string[]
    {
        "To improve follow-up and hiring decisions",
        "To increase advertising",
        "To calculate payroll",
        "To replace interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A recruiter notices a candidate's experience does not fully match the job. What should they do first?",
    options = new string[]
    {
        "Compare the candidate's transferable skills to the job requirements",
        "Reject immediately",
        "Ignore the experience gap",
        "Offer the job"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the purpose of asking open-ended questions during a phone screen?",
    options = new string[]
    {
        "To better understand the candidate's experience and communication skills",
        "To shorten the interview",
        "To discuss payroll",
        "To complete onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is relationship-building considered an important recruiting skill?",
    options = new string[]
    {
        "Strong relationships increase future placement opportunities",
        "It replaces sourcing",
        "It eliminates interviews",
        "It reduces compliance"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is one advantage of maintaining an organized recruiting pipeline?",
    options = new string[]
    {
        "Recruiters can quickly identify candidates for future openings",
        "It replaces databases",
        "It reduces interviews",
        "It eliminates documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A recruiter receives a referral from a current employee. What should happen next?",
    options = new string[]
    {
        "Evaluate the referral using the same hiring standards as every other candidate",
        "Automatically hire the referral",
        "Skip the screening process",
        "Ignore the referral"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters verify employment history?",
    options = new string[]
    {
        "To confirm the candidate's experience is accurate",
        "To determine payroll",
        "To calculate taxes",
        "To create marketing materials"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the benefit of using multiple sourcing channels?",
    options = new string[]
    {
        "It increases access to qualified candidates",
        "It eliminates interviews",
        "It reduces communication",
        "It replaces databases"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What should recruiters do when a candidate is interested but unavailable for the current opening?",
    options = new string[]
    {
        "Maintain the relationship for future opportunities",
        "Delete the profile",
        "Reject permanently",
        "Stop communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters review resumes before making first contact?",
    options = new string[]
    {
        "To prepare relevant questions and understand the candidate's background",
        "To shorten interviews",
        "To reduce sourcing",
        "To eliminate follow-up"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A candidate asks about company culture. What should the recruiter do?",
    options = new string[]
    {
        "Provide an honest overview based on available information",
        "Guess the answer",
        "Avoid the question",
        "Change the subject"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is consistency important when screening candidates?",
    options = new string[]
    {
        "It promotes fairness and objective hiring decisions",
        "It increases salaries",
        "It replaces ATS systems",
        "It eliminates documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is one purpose of maintaining candidate records?",
    options = new string[]
    {
        "To support future recruiting efforts",
        "To replace interviews",
        "To reduce compliance",
        "To eliminate sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What should recruiters do after completing a successful phone screen?",
    options = new string[]
    {
        "Document the results and determine the next hiring step",
        "Delete the notes",
        "Close the job",
        "Wait indefinitely"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters understand the responsibilities of the position they are filling?",
    options = new string[]
    {
        "To better evaluate candidate qualifications",
        "To complete payroll",
        "To reduce sourcing",
        "To eliminate interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Which habit improves recruiting efficiency over time?",
    options = new string[]
    {
        "Following a repeatable hiring process",
        "Starting over with every opening",
        "Ignoring previous notes",
        "Avoiding databases"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A recruiter identifies a highly qualified passive candidate. What is the best approach?",
    options = new string[]
    {
        "Reach out professionally and explain the opportunity",
        "Wait for them to apply",
        "Ignore the candidate",
        "Send multiple messages every day"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters continue learning about their industry?",
    options = new string[]
    {
        "Hiring markets and recruiting strategies continue to evolve",
        "It eliminates compliance",
        "It replaces sourcing",
        "It shortens interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is one reason recruiters should maintain professional communication throughout the hiring process?",
    options = new string[]
    {
        "It builds trust with both candidates and clients",
        "It increases payroll",
        "It replaces onboarding",
        "It eliminates screening"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters avoid making assumptions during candidate evaluations?",
    options = new string[]
    {
        "Decisions should be based on verified information and evidence",
        "It shortens interviews",
        "It reduces sourcing",
        "It eliminates documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What should happen if a recruiter identifies missing information during screening?",
    options = new string[]
    {
        "Clarify the information before moving forward",
        "Ignore the issue",
        "Reject immediately",
        "Submit the candidate anyway"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is candidate follow-up considered part of effective recruiting?",
    options = new string[]
    {
        "It keeps qualified candidates engaged throughout the hiring process",
        "It replaces interviews",
        "It reduces compliance",
        "It eliminates sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Which recruiter demonstrates the strongest long-term strategy?",
    options = new string[]
    {
        "One who continuously builds and maintains a qualified talent network",
        "One who only recruits when positions open",
        "One who avoids follow-up",
        "One who ignores passive candidates"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the overall goal of a structured recruiting process?",
    options = new string[]
    {
        "To consistently identify, evaluate, and place qualified candidates efficiently",
        "To reduce communication",
        "To eliminate databases",
        "To avoid interviews"
    },
    correctAnswer = 0
},
new Question
{
    level = 3,
    question = "Why should recruiters use a structured phone script?",
    options = new string[]
    {
        "To ensure important information is consistently covered",
        "To shorten resumes",
        "To avoid candidate questions",
        "To replace interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the primary objective of an initial outreach call?",
    options = new string[]
    {
        "Determine candidate interest and qualifications",
        "Negotiate salary",
        "Complete onboarding",
        "Verify payroll"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters ask candidates about their current employment situation?",
    options = new string[]
    {
        "To understand availability and potential fit",
        "To calculate taxes",
        "To determine vacation time",
        "To verify insurance"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A candidate is hesitant about changing jobs. What should the recruiter do?",
    options = new string[]
    {
        "Understand the candidate's concerns before discussing the opportunity",
        "End the conversation",
        "Pressure the candidate",
        "Remove the candidate"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters maintain a clean and organized candidate database?",
    options = new string[]
    {
        "To improve future searches and follow-up",
        "To reduce interviews",
        "To eliminate sourcing",
        "To replace resumes"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is one benefit of comparing inbound and outbound recruiting methods?",
    options = new string[]
    {
        "It helps determine the most effective sourcing strategy",
        "It eliminates interviews",
        "It reduces documentation",
        "It replaces ATS systems"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters update candidate records immediately after conversations?",
    options = new string[]
    {
        "To ensure information remains accurate and complete",
        "To shorten interviews",
        "To reduce emails",
        "To eliminate follow-up"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A recruiter discovers duplicate candidate records. What is the best action?",
    options = new string[]
    {
        "Merge or clean the records to maintain data quality",
        "Keep both records",
        "Delete both records",
        "Ignore the duplicates"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is candidate organization important during high-volume recruiting?",
    options = new string[]
    {
        "It prevents missed opportunities and improves efficiency",
        "It reduces compliance",
        "It replaces phone screens",
        "It increases advertising"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the advantage of tracking recruiting activities?",
    options = new string[]
    {
        "It allows recruiters to evaluate performance and improve processes",
        "It replaces interviews",
        "It eliminates sourcing",
        "It reduces hiring"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters maintain professional notes instead of relying on memory?",
    options = new string[]
    {
        "Accurate records improve future decision-making",
        "It reduces paperwork",
        "It replaces CRM systems",
        "It eliminates communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What should recruiters verify before scheduling the next interview?",
    options = new string[]
    {
        "That the candidate meets the minimum job qualifications",
        "Their tax documents",
        "Their vacation plans",
        "Their banking information"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters continue sourcing even when positions are filled?",
    options = new string[]
    {
        "To maintain a healthy future talent pipeline",
        "To increase payroll",
        "To reduce interviews",
        "To eliminate ATS systems"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the purpose of lead management in recruiting?",
    options = new string[]
    {
        "Organize and monitor potential candidates throughout the hiring process",
        "Complete payroll",
        "Manage office supplies",
        "Process invoices"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A recruiter receives several applications from qualified candidates. What should guide the order of review?",
    options = new string[]
    {
        "Job requirements and candidate qualifications",
        "Application time only",
        "Alphabetical order",
        "Age"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters prepare before candidate calls?",
    options = new string[]
    {
        "Preparation leads to more productive conversations",
        "It eliminates documentation",
        "It replaces sourcing",
        "It reduces follow-up"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is one benefit of documenting recruiting workflows?",
    options = new string[]
    {
        "It improves consistency across hiring activities",
        "It increases salaries",
        "It replaces training",
        "It eliminates compliance"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters build trust during conversations?",
    options = new string[]
    {
        "Trust increases candidate engagement and communication",
        "It replaces interviews",
        "It reduces sourcing",
        "It eliminates databases"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the purpose of maintaining candidate pipelines?",
    options = new string[]
    {
        "To quickly respond to future hiring needs",
        "To reduce interviews",
        "To eliminate sourcing",
        "To replace CRM software"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters revisit previous candidates when new openings become available?",
    options = new string[]
    {
        "Qualified candidates may now be a strong fit",
        "To increase paperwork",
        "To avoid sourcing",
        "To reduce interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the value of learning from previous placements?",
    options = new string[]
    {
        "It helps improve future recruiting decisions",
        "It replaces onboarding",
        "It reduces payroll",
        "It eliminates sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters consistently review their recruiting process?",
    options = new string[]
    {
        "To identify opportunities for continuous improvement",
        "To eliminate interviews",
        "To reduce communication",
        "To replace ATS software"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What should recruiters do if they identify a bottleneck in the hiring process?",
    options = new string[]
    {
        "Investigate the cause and improve the workflow",
        "Ignore it",
        "Restart recruiting",
        "Close the position"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is recruiter adaptability important?",
    options = new string[]
    {
        "Hiring markets, clients, and candidate expectations continually change",
        "It reduces documentation",
        "It eliminates interviews",
        "It replaces sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Which principle best summarizes effective recruiting?",
    options = new string[]
    {
        "Build relationships, follow a structured process, and make informed hiring decisions",
        "Hire as quickly as possible",
        "Recruit only when jobs open",
        "Focus only on resumes"
    },
    correctAnswer = 0
},
new Question
{
    level = 3,
    question = "What is one sign of an effective recruiter?",
    options = new string[]
    {
        "They listen carefully before making recommendations",
        "They speak most of the time",
        "They rush interviews",
        "They avoid questions"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters avoid overselling a position?",
    options = new string[]
    {
        "Setting realistic expectations improves long-term retention",
        "It increases applications",
        "It shortens interviews",
        "It reduces paperwork"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What should a recruiter do if a candidate's expectations don't match the position?",
    options = new string[]
    {
        "Discuss the differences honestly and determine whether there is still a fit",
        "Ignore the issue",
        "Promise changes that don't exist",
        "End the conversation immediately"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters understand a candidate's career goals?",
    options = new string[]
    {
        "To determine whether the opportunity aligns with those goals",
        "To negotiate taxes",
        "To process payroll",
        "To schedule onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Which communication style is most effective during recruiting?",
    options = new string[]
    {
        "Professional, clear, and respectful",
        "Aggressive and rushed",
        "Informal and unstructured",
        "Minimal communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters ask follow-up questions?",
    options = new string[]
    {
        "To clarify information and better evaluate qualifications",
        "To make interviews longer",
        "To avoid documentation",
        "To increase advertising"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the value of preparing before speaking with a hiring manager?",
    options = new string[]
    {
        "It allows the recruiter to ask informed questions and understand expectations",
        "It replaces sourcing",
        "It shortens resumes",
        "It reduces compliance"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters keep clients updated during the hiring process?",
    options = new string[]
    {
        "Clear communication builds trust and improves collaboration",
        "It replaces interviews",
        "It reduces sourcing",
        "It eliminates documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is one reason candidates stop responding to recruiters?",
    options = new string[]
    {
        "Poor communication or delayed follow-up",
        "Too much documentation",
        "Payroll processing",
        "Office location"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters verify that candidates are genuinely interested before scheduling interviews?",
    options = new string[]
    {
        "It reduces wasted time for both the client and the candidate",
        "It increases paperwork",
        "It replaces screening",
        "It reduces compliance"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "A candidate has excellent technical skills but poor communication. What should the recruiter do?",
    options = new string[]
    {
        "Evaluate the communication concern alongside the job requirements before making a recommendation",
        "Ignore the concern",
        "Automatically reject the candidate",
        "Guarantee placement"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is recruiter credibility important?",
    options = new string[]
    {
        "Candidates are more likely to trust accurate and honest guidance",
        "It increases payroll",
        "It eliminates sourcing",
        "It replaces ATS systems"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What should a recruiter do when they don't know the answer to a candidate's question?",
    options = new string[]
    {
        "Tell the candidate they will confirm the information and follow up",
        "Guess",
        "Change the topic",
        "Ignore the question"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters manage their workload effectively?",
    options = new string[]
    {
        "Organization improves responsiveness and placement success",
        "It eliminates interviews",
        "It reduces sourcing",
        "It replaces CRM software"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Which action demonstrates respect for a candidate's time?",
    options = new string[]
    {
        "Arriving prepared and communicating promptly",
        "Canceling without notice",
        "Delaying responses",
        "Ignoring emails"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters understand the hiring timeline?",
    options = new string[]
    {
        "It helps set realistic expectations for candidates and clients",
        "It increases advertising",
        "It replaces sourcing",
        "It reduces documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What should happen after a candidate completes an interview?",
    options = new string[]
    {
        "The recruiter should gather feedback and communicate next steps",
        "Close the candidate's file",
        "Wait indefinitely",
        "Remove the candidate"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why is confidentiality important in recruiting?",
    options = new string[]
    {
        "Candidate information should be handled professionally and appropriately",
        "It reduces interviews",
        "It increases applications",
        "It replaces CRM software"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the benefit of developing strong listening skills as a recruiter?",
    options = new string[]
    {
        "Better understanding leads to better hiring decisions",
        "It reduces documentation",
        "It replaces sourcing",
        "It eliminates follow-up"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters maintain professionalism even when a placement is unsuccessful?",
    options = new string[]
    {
        "Today's unsuccessful candidate may become tomorrow's successful placement",
        "It increases salaries",
        "It replaces interviews",
        "It reduces compliance"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is one purpose of asking candidates about their availability?",
    options = new string[]
    {
        "To determine whether they can realistically move through the hiring process",
        "To calculate payroll",
        "To process benefits",
        "To verify credentials"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters continuously improve their recruiting techniques?",
    options = new string[]
    {
        "Stronger recruiting practices produce better hiring outcomes over time",
        "It eliminates sourcing",
        "It replaces ATS systems",
        "It reduces interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is one characteristic of an effective candidate experience?",
    options = new string[]
    {
        "Timely communication and transparency throughout the hiring process",
        "Long delays",
        "Limited updates",
        "Unclear expectations"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "Why should recruiters balance speed with quality?",
    options = new string[]
    {
        "Hiring quickly is valuable, but selecting the right candidate is more important",
        "Speed is always more important",
        "Quality doesn't matter",
        "Hiring should be delayed indefinitely"
    },
    correctAnswer = 0
},

new Question
{
    level = 3,
    question = "What is the ultimate objective of professional recruiting?",
    options = new string[]
    {
        "Connect qualified candidates with the right opportunities while serving both the client and the candidate effectively",
        "Fill jobs as quickly as possible",
        "Conduct interviews only",
        "Build the largest database possible"
    },
    correctAnswer = 0
},

// =========================
 // LEVEL 4 — Compliance Lead
 // =========================

/*new Question{level=4,question="Compliance ensures employees follow?",options=new string[]{"Rules","Rumors","Memes","Games"},correctAnswer=0},
new Question{level=4,question="Policies help companies?",options=new string[]{"Maintain standards","Waste time","Create confusion","Reduce focus"},correctAnswer=0},
new Question{level=4,question="Compliance training teaches?",options=new string[]{"Company rules","Gaming","Cooking","Driving"},correctAnswer=0},
new Question{level=4,question="A compliance lead monitors?",options=new string[]{"Regulations","Movies","Sports","Weather"},correctAnswer=0},
new Question{level=4,question="Following laws prevents?",options=new string[]{"Legal issues","Success","Teamwork","Focus"},correctAnswer=0},
new Question{level=4,question="Confidential information should be?",options=new string[]{"Protected","Shared publicly","Ignored","Deleted"},correctAnswer=0},
new Question{level=4,question="Workplace ethics means?",options=new string[]{"Doing right things","Ignoring rules","Breaking laws","Cheating"},correctAnswer=0},
new Question{level=4,question="Compliance improves?",options=new string[]{"Trust","Confusion","Arguments","Stress"},correctAnswer=0},
new Question{level=4,question="Audits help check?",options=new string[]{"Rule compliance","Music taste","Office design","Sports skills"},correctAnswer=0},
new Question{level=4,question="A compliance issue should be?",options=new string[]{"Reported","Ignored","Hidden","Laughed at"},correctAnswer=0},
new Question{level=4,question="Data privacy is important because?",options=new string[]{"Protects information","Wastes time","Creates problems","Reduces teamwork"},correctAnswer=0},
new Question{level=4,question="Compliance officers should be?",options=new string[]{"Detail-oriented","Careless","Lazy","Unfocused"},correctAnswer=0},
new Question{level=4,question="Policies should be?",options=new string[]{"Clear","Confusing","Hidden","Random"},correctAnswer=0},
new Question{level=4,question="Ethical workplaces encourage?",options=new string[]{"Honesty","Cheating","Fraud","Lies"},correctAnswer=0},
new Question{level=4,question="Compliance reduces?",options=new string[]{"Risk","Success","Focus","Communication"},correctAnswer=0},
new Question{level=4,question="Employees should report?",options=new string[]{"Violations","Birthdays","Songs","Movies"},correctAnswer=0},
new Question{level=4,question="A company policy is?",options=new string[]{"Guideline","Game","Joke","Rumor"},correctAnswer=0},
new Question{level=4,question="Compliance checks ensure?",options=new string[]{"Standards are followed","Music is loud","Games are fun","Coffee is hot"},correctAnswer=0},
new Question{level=4,question="Workplace safety rules protect?",options=new string[]{"Employees","Computers","Walls","Cars"},correctAnswer=0},
new Question{level=4,question="Good compliance improves?",options=new string[]{"Reputation","Confusion","Arguments","Mistakes"},correctAnswer=0},
new Question{level=4,question="Fraud means?",options=new string[]{"Dishonest behavior","Teamwork","Planning","Scheduling"},correctAnswer=0},
new Question{level=4,question="Compliance leaders should communicate?",options=new string[]{"Clearly","Rudely","Aggressively","Silently"},correctAnswer=0},
new Question{level=4,question="Company standards help?",options=new string[]{"Maintain quality","Create confusion","Reduce focus","Increase stress"},correctAnswer=0},
new Question{level=4,question="Regulations are usually created by?",options=new string[]{"Authorities","Gamers","Singers","Athletes"},correctAnswer=0},
new Question{level=4,question="Compliance training should be?",options=new string[]{"Regular","Never","Random","Rare"},correctAnswer=0},
new Question{level=4,question="Ethical behavior builds?",options=new string[]{"Trust","Confusion","Fear","Stress"},correctAnswer=0},
new Question{level=4,question="Breaking compliance rules may cause?",options=new string[]{"Penalties","Rewards","Celebration","Promotion"},correctAnswer=0},
new Question{level=4,question="Compliance helps companies stay?",options=new string[]{"Legal","Confused","Slow","Silent"},correctAnswer=0},
new Question{level=4,question="Risk assessment helps identify?",options=new string[]{"Potential problems","Music","Movies","Games"},correctAnswer=0},
new Question{level=4,question="A compliance lead values?",options=new string[]{"Integrity","Cheating","Dishonesty","Excuses"},correctAnswer=0},*/

new Question
{
    level = 4,
    question = "What is the primary purpose of creating a digital marketing strategy?",
    options = new string[]
    {
        "Increase advertising costs",
        "Align marketing activities with business goals",
        "Replace sales staff",
        "Build websites"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which business objective is best measured using Key Performance Indicators (KPIs)?",
    options = new string[]
    {
        "Employee birthdays",
        "Marketing performance",
        "Office supplies",
        "Computer inventory"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is a KPI?",
    options = new string[]
    {
        "Key Product Information",
        "Key Performance Indicator",
        "Knowledge Process Integration",
        "Key Promotion Index"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which KPI would best measure the success of an online sales campaign?",
    options = new string[]
    {
        "Bounce Rate",
        "Conversion Rate",
        "Screen Resolution",
        "CPU Speed"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which KPI measures how many people visit a website?",
    options = new string[]
    {
        "Conversion Rate",
        "Website Traffic",
        "Revenue Margin",
        "Bounce Rate"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which marketing activity is most effective for increasing long-term organic traffic?",
    options = new string[]
    {
        "Paid Ads Only",
        "SEO and quality content creation",
        "Cold Calling",
        "Print Advertising"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why is high-quality content valuable?",
    options = new string[]
    {
        "It reduces internet costs",
        "It builds trust and attracts potential customers",
        "It replaces advertising",
        "It lowers taxes"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which content type is most effective for answering customer questions?",
    options = new string[]
    {
        "Random advertisements",
        "Educational articles and guides",
        "Spam emails",
        "Pop-up ads"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the purpose of a content calendar?",
    options = new string[]
    {
        "Track employee attendance",
        "Plan and organize marketing content",
        "Manage payroll",
        "Monitor inventory"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses publish content consistently?",
    options = new string[]
    {
        "Increase storage space",
        "Build audience trust and engagement",
        "Improve processor speed",
        "Reduce competition"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which social media strategy is most effective?",
    options = new string[]
    {
        "Posting randomly",
        "Sharing valuable and consistent content",
        "Posting only advertisements",
        "Ignoring audience comments"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses respond to customer comments online?",
    options = new string[]
    {
        "Improve hardware",
        "Build relationships and customer trust",
        "Increase website speed",
        "Reduce SEO"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which factor has the greatest impact on customer trust online?",
    options = new string[]
    {
        "Large fonts",
        "Consistent branding and valuable content",
        "Flash animations",
        "Background music"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which business practice encourages repeat customers?",
    options = new string[]
    {
        "Ignoring feedback",
        "Providing excellent customer experiences",
        "Increasing prices unnecessarily",
        "Reducing communication"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses monitor online reviews?",
    options = new string[]
    {
        "Increase RAM",
        "Understand customer satisfaction and improve service",
        "Improve Wi-Fi",
        "Increase taxes"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which response to a negative online review demonstrates professionalism?",
    options = new string[]
    {
        "Ignore it",
        "Delete it",
        "Respond respectfully and work toward a solution",
        "Argue with the customer"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "A website receives many visitors but very few purchases. What should be evaluated first?",
    options = new string[]
    {
        "Office furniture",
        "Landing page and conversion process",
        "Printer settings",
        "Computer monitor"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why is user experience (UX) important?",
    options = new string[]
    {
        "It improves processor speed",
        "It helps visitors accomplish tasks easily",
        "It increases storage",
        "It replaces marketing"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which website characteristic most improves user experience?",
    options = new string[]
    {
        "Slow loading pages",
        "Simple navigation and clear information",
        "Auto-playing videos",
        "Excessive pop-ups"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses avoid broken links on their website?",
    options = new string[]
    {
        "They improve SEO",
        "They frustrate users and reduce credibility",
        "They increase conversions",
        "They improve rankings"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the purpose of website testing before launch?",
    options = new string[]
    {
        "Increase advertising",
        "Identify problems before customers experience them",
        "Replace SEO",
        "Improve hardware"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which practice best improves website accessibility?",
    options = new string[]
    {
        "Using small unreadable text",
        "Clear navigation and readable content",
        "Flash-only pages",
        "Hidden menus"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the primary purpose of measuring Return on Investment (ROI)?",
    options = new string[]
    {
        "Count employees",
        "Determine whether marketing efforts generate value",
        "Improve bandwidth",
        "Increase website traffic"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should marketing budgets be reviewed regularly?",
    options = new string[]
    {
        "Increase expenses",
        "Allocate resources to the highest-performing strategies",
        "Reduce customers",
        "Replace analytics"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which statement best describes successful digital marketing management?",
    options = new string[]
    {
        "Set campaigns once and ignore them",
        "Plan strategically, measure performance, optimize continuously, and focus on customer needs",
        "Spend the largest budget possible",
        "Focus only on one marketing channel"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is digital marketing?",
    options = new string[]
    {
        "Selling only through social media",
        "Marketing using digital channels to promote products and services",
        "Cold calling customers",
        "Printing advertisements"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the primary benefit of digital marketing?",
    options = new string[]
    {
        "Guaranteed sales",
        "Measurable and targeted marketing campaigns",
        "Free advertising",
        "Eliminates competition"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which digital channel helps businesses appear in Google search results?",
    options = new string[]
    {
        "Email",
        "Search Engines",
        "Television",
        "Newspapers"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What does SEO stand for?",
    options = new string[]
    {
        "Search Engine Optimization",
        "Sales Engine Operations",
        "Search Entry Optimization",
        "Sales Entry Operations"
    },
    correctAnswer = 0
},
new Question
{
    level = 4,
    question = "What is the primary goal of SEO?",
    options = new string[]
    {
        "Increase payroll",
        "Improve a website's visibility in search engine results",
        "Build mobile apps",
        "Increase office productivity"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What does SEM stand for?",
    options = new string[]
    {
        "Search Engine Marketing",
        "Sales Email Management",
        "Search Email Monitoring",
        "Sales Engine Management"
    },
    correctAnswer = 0
},
new Question
{
    level = 4,
    question = "Which marketing strategy involves paying for advertisements on search engines?",
    options = new string[]
    {
        "SEO",
        "Content Marketing",
        "Search Engine Marketing (SEM)",
        "Email Marketing"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "Which factor should be identified before launching a digital marketing campaign?",
    options = new string[]
    {
        "Employee birthdays",
        "Business goals",
        "Office layout",
        "Printer model"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should a business define its target audience?",
    options = new string[]
    {
        "To increase taxes",
        "To deliver relevant marketing messages",
        "To reduce inventory",
        "To avoid competitors"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is a customer persona?",
    options = new string[]
    {
        "A competitor profile",
        "A fictional representation of an ideal customer",
        "An employee handbook",
        "A pricing strategy"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the primary purpose of keyword research?",
    options = new string[]
    {
        "Improve printer performance",
        "Identify search terms customers use online",
        "Increase internet speed",
        "Reduce website traffic"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which keyword is generally more valuable?",
    options = new string[]
    {
        "Random words",
        "Keywords relevant to customer searches",
        "Difficult technical terms",
        "Company slogans only"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is a landing page?",
    options = new string[]
    {
        "A company newsletter",
        "A webpage designed to encourage a specific action",
        "A homepage backup",
        "A server configuration page"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is a Call-to-Action (CTA)?",
    options = new string[]
    {
        "A customer complaint",
        "A prompt encouraging users to take a desired action",
        "A payment receipt",
        "A company logo"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which metric measures the percentage of visitors who complete a desired action?",
    options = new string[]
    {
        "Bounce Rate",
        "Conversion Rate",
        "Click Speed",
        "Engagement Score"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What does Google Analytics primarily measure?",
    options = new string[]
    {
        "Printer usage",
        "Website performance and visitor behavior",
        "Hard drive space",
        "CPU temperature"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which Google tool helps website owners monitor search performance?",
    options = new string[]
    {
        "Google Sheets",
        "Google Search Console",
        "Google Drive",
        "Google Docs"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses monitor website analytics regularly?",
    options = new string[]
    {
        "To increase taxes",
        "To improve marketing decisions using data",
        "To redesign logos",
        "To reduce staffing"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is content marketing?",
    options = new string[]
    {
        "Sending invoices",
        "Creating valuable content to attract and engage customers",
        "Cold calling prospects",
        "Hiring employees"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which platform is primarily used for video marketing?",
    options = new string[]
    {
        "Excel",
        "YouTube",
        "Outlook",
        "Word"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why is mobile optimization important?",
    options = new string[]
    {
        "Computers no longer exist",
        "Many users browse websites using mobile devices",
        "It replaces SEO",
        "It increases office productivity"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is email marketing primarily used for?",
    options = new string[]
    {
        "Repair computers",
        "Build relationships and communicate with customers",
        "Install software",
        "Process payroll"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which digital marketing activity helps businesses reconnect with previous website visitors?",
    options = new string[]
    {
        "Cold Calling",
        "Remarketing",
        "Networking",
        "Direct Mail"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the purpose of measuring KPIs (Key Performance Indicators)?",
    options = new string[]
    {
        "Increase salaries",
        "Evaluate whether marketing objectives are being achieved",
        "Reduce advertising",
        "Improve hardware performance"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which statement best summarizes an effective digital marketing strategy?",
    options = new string[]
    {
        "Post randomly and hope for results",
        "Define goals, understand your audience, create valuable content, measure performance, and continuously improve",
        "Spend the largest advertising budget possible",
        "Focus only on social media"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why is understanding your target audience important?",
    options = new string[]
    {
        "Reduce website traffic",
        "Create relevant products, services, and marketing messages",
        "Increase taxes",
        "Hire more employees"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is a customer journey?",
    options = new string[]
    {
        "A company vacation",
        "The steps a customer takes before, during, and after making a purchase",
        "A shipping route",
        "An employee orientation"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which stage of the customer journey usually comes first?",
    options = new string[]
    {
        "Purchase",
        "Loyalty",
        "Awareness",
        "Advocacy"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "What is the purpose of brand consistency?",
    options = new string[]
    {
        "Change logos frequently",
        "Build recognition and customer trust",
        "Increase website loading time",
        "Reduce advertising"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which factor most improves a website's credibility?",
    options = new string[]
    {
        "Flash animations",
        "Clear contact information and professional content",
        "Auto-playing music",
        "Large image files"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses optimize websites for mobile devices?",
    options = new string[]
    {
        "Computers are obsolete",
        "Many users browse primarily on smartphones and tablets",
        "Mobile devices load slower",
        "Search engines require tablets"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the primary purpose of website navigation?",
    options = new string[]
    {
        "Display advertisements",
        "Help visitors quickly locate information",
        "Improve processor speed",
        "Increase storage"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should website pages load quickly?",
    options = new string[]
    {
        "Reduce employee workload",
        "Improve user experience and search rankings",
        "Increase image size",
        "Replace SEO"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which factor has the greatest influence on visitor engagement?",
    options = new string[]
    {
        "Complicated menus",
        "Useful, relevant content",
        "Large file downloads",
        "Excessive pop-ups"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the purpose of a homepage?",
    options = new string[]
    {
        "Store backups",
        "Introduce visitors to the business and guide them to important information",
        "Display accounting reports",
        "Install software"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses regularly update website content?",
    options = new string[]
    {
        "Increase taxes",
        "Keep information accurate and improve search visibility",
        "Slow competitors",
        "Reduce traffic"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the primary purpose of a blog?",
    options = new string[]
    {
        "Process payroll",
        "Provide valuable information that attracts and educates customers",
        "Replace customer support",
        "Store documents"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which type of content most helps establish authority online?",
    options = new string[]
    {
        "Random advertisements",
        "Educational and informative content",
        "Empty web pages",
        "Duplicate content"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses understand competitor websites?",
    options = new string[]
    {
        "Copy everything exactly",
        "Identify opportunities for improvement and differentiation",
        "Eliminate SEO",
        "Increase expenses"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which metric measures the percentage of visitors leaving after viewing only one page?",
    options = new string[]
    {
        "Conversion Rate",
        "Click-Through Rate",
        "Bounce Rate",
        "Engagement Rate"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "A high bounce rate may indicate:",
    options = new string[]
    {
        "Better conversions",
        "Visitors are not finding what they expected",
        "Improved SEO automatically",
        "Faster internet speeds"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is a conversion?",
    options = new string[]
    {
        "A website redesign",
        "A visitor completing a desired business goal",
        "A software update",
        "A browser download"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which action is considered a conversion?",
    options = new string[]
    {
        "Closing the browser",
        "Submitting a contact form or making a purchase",
        "Clearing browser history",
        "Printing a webpage"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses measure conversion rates?",
    options = new string[]
    {
        "Increase payroll",
        "Evaluate marketing effectiveness",
        "Improve hardware performance",
        "Reduce staffing"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which marketing approach focuses on providing value before asking for a sale?",
    options = new string[]
    {
        "Cold Calling",
        "Content Marketing",
        "Door-to-Door Sales",
        "Telemarketing"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why is trust important in digital marketing?",
    options = new string[]
    {
        "It increases internet speed",
        "Customers are more likely to buy from businesses they trust",
        "It reduces website traffic",
        "It eliminates advertising"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the primary purpose of social proof?",
    options = new string[]
    {
        "Increase taxes",
        "Build credibility through reviews, testimonials, and customer experiences",
        "Replace SEO",
        "Improve bandwidth"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which business practice best improves long-term online success?",
    options = new string[]
    {
        "Constantly changing strategies",
        "Measuring results and continuously improving campaigns",
        "Ignoring analytics",
        "Building one webpage only"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which statement best summarizes effective digital marketing?",
    options = new string[]
    {
        "Advertise everywhere without a plan",
        "Understand your audience, create value, measure results, and continually improve",
        "Spend the most money possible",
        "Focus on one platform forever"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the primary purpose of performing a SWOT analysis?",
    options = new string[]
    {
        "Create advertisements",
        "Evaluate a business's internal and external environment",
        "Hire employees",
        "Increase website speed"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which element of SWOT represents internal positive factors?",
    options = new string[]
    {
        "Threats",
        "Weaknesses",
        "Strengths",
        "Opportunities"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "Which element of SWOT represents external conditions a business can take advantage of?",
    options = new string[]
    {
        "Weaknesses",
        "Opportunities",
        "Strengths",
        "Costs"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which element of SWOT represents external risks that could negatively affect a business?",
    options = new string[]
    {
        "Assets",
        "Resources",
        "Threats",
        "Objectives"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "Which element of SWOT identifies internal limitations that may reduce success?",
    options = new string[]
    {
        "Opportunities",
        "Weaknesses",
        "Strengths",
        "Marketing"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "A business has excellent products but very little brand awareness. This is an example of a:",
    options = new string[]
    {
        "Strength",
        "Opportunity",
        "Weakness",
        "Threat"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "A new market with growing customer demand is best classified as a:",
    options = new string[]
    {
        "Weakness",
        "Strength",
        "Opportunity",
        "Threat"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "A new competitor entering your market is considered a:",
    options = new string[]
    {
        "Strength",
        "Threat",
        "Opportunity",
        "Objective"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses regularly perform market research?",
    options = new string[]
    {
        "Reduce internet speed",
        "Understand customer needs and market changes",
        "Replace SEO",
        "Increase payroll"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is market segmentation?",
    options = new string[]
    {
        "Increasing prices",
        "Dividing customers into groups with similar characteristics",
        "Building websites",
        "Creating advertisements"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which customer characteristic is an example of demographic segmentation?",
    options = new string[]
    {
        "Interests",
        "Shopping behavior",
        "Age",
        "Website visits"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "Which customer characteristic is an example of geographic segmentation?",
    options = new string[]
    {
        "Income",
        "Occupation",
        "Location",
        "Education"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "Which customer characteristic is an example of behavioral segmentation?",
    options = new string[]
    {
        "Gender",
        "Country",
        "Purchasing habits",
        "Age"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "Why should businesses create customer personas?",
    options = new string[]
    {
        "Improve hardware",
        "Better understand customer needs and buying behavior",
        "Increase storage",
        "Reduce website traffic"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which factor is most important when creating a customer persona?",
    options = new string[]
    {
        "Favorite movie",
        "Customer goals and challenges",
        "Computer model",
        "Office location"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the purpose of a value proposition?",
    options = new string[]
    {
        "Increase taxes",
        "Explain why customers should choose your business over competitors",
        "Improve processor speed",
        "Reduce staffing"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which statement best describes a strong value proposition?",
    options = new string[]
    {
        "Focuses only on price",
        "Clearly communicates customer benefits and unique value",
        "Uses technical jargon only",
        "Avoids customer needs"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "What is the primary objective of competitor analysis?",
    options = new string[]
    {
        "Copy competitors exactly",
        "Identify strengths, weaknesses, and opportunities to differentiate",
        "Increase payroll",
        "Reduce marketing"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Why should businesses monitor competitor websites?",
    options = new string[]
    {
        "Change their logo",
        "Learn industry trends and identify competitive advantages",
        "Replace marketing",
        "Improve hardware"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "Which marketing objective is an example of a SMART goal?",
    options = new string[]
    {
        "Increase sales someday",
        "Improve marketing",
        "Increase website leads by 20% within six months",
        "Get more customers"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "What does the \"M\" in SMART goals stand for?",
    options = new string[]
    {
        "Marketing",
        "Management",
        "Measurable",
        "Motivation"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "Why should business objectives be measurable?",
    options = new string[]
    {
        "Increase website colors",
        "Track progress and evaluate success",
        "Improve internet speed",
        "Reduce advertising"
    },
    correctAnswer = 1
},
new Question
{
    level = 4,
    question = "A business receives high website traffic but very few sales. Which metric should be analyzed first?",
    options = new string[]
    {
        "Screen resolution",
        "CPU speed",
        "Conversion Rate",
        "Hard drive capacity"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "If visitors leave a webpage almost immediately, which metric is most likely increasing?",
    options = new string[]
    {
        "Conversion Rate",
        "Click-Through Rate",
        "Bounce Rate",
        "Revenue Growth"
    },
    correctAnswer = 2
},
new Question
{
    level = 4,
    question = "Which action demonstrates a data-driven marketing strategy?",
    options = new string[]
    {
        "Making decisions based on assumptions",
        "Using analytics to improve future campaigns",
        "Ignoring customer behavior",
        "Running the same campaign indefinitely"
    },
    correctAnswer = 1
},

new Question
{
    level = 5,
    question = "What is the primary purpose of credentialing a healthcare provider?",
    options = new string[]
    {
        "Verify that the provider meets professional and regulatory requirements",
        "Process payroll",
        "Schedule interviews",
        "Assign office space"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is verifying a provider's NPI important?",
    options = new string[]
    {
        "It confirms the provider's professional identity",
        "It determines salary",
        "It schedules appointments",
        "It creates tax records"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What should a recruiter do if a provider's credentialing file is incomplete?",
    options = new string[]
    {
        "Request the missing documentation before proceeding",
        "Submit the file anyway",
        "Ignore the missing documents",
        "Close the position"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why are background checks important in healthcare recruiting?",
    options = new string[]
    {
        "They help protect patients and organizations by verifying candidate suitability",
        "They determine compensation",
        "They shorten onboarding",
        "They replace interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Before presenting a healthcare provider to a client, what should the recruiter verify?",
    options = new string[]
    {
        "Required credentials, licenses, and documentation",
        "Vacation schedule",
        "Payroll information",
        "Social media profiles"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is documentation accuracy critical during credentialing?",
    options = new string[]
    {
        "Errors can delay or prevent placements",
        "It improves marketing",
        "It reduces interviews",
        "It increases compensation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the recruiter's responsibility when licensing information cannot be verified?",
    options = new string[]
    {
        "Resolve the discrepancy before submission",
        "Ignore the issue",
        "Submit the candidate anyway",
        "Ask the client to verify it"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should healthcare recruiters follow established compliance procedures?",
    options = new string[]
    {
        "To reduce legal and operational risk",
        "To shorten interviews",
        "To increase advertising",
        "To eliminate documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one consequence of missing credentialing documents?",
    options = new string[]
    {
        "Delayed onboarding or placement",
        "Higher salary",
        "Faster hiring",
        "Better candidate experience"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which mindset best supports healthcare compliance?",
    options = new string[]
    {
        "Verify first, submit second",
        "Submit first, verify later",
        "Skip documentation",
        "Assume everything is correct"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters maintain organized credentialing files?",
    options = new string[]
    {
        "To quickly retrieve and verify required information",
        "To reduce candidate communication",
        "To replace ATS software",
        "To eliminate sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the benefit of using a credentialing checklist?",
    options = new string[]
    {
        "It reduces the likelihood of missing required items",
        "It replaces background checks",
        "It shortens interviews",
        "It increases referrals"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A provider has an expired professional license. What should happen next?",
    options = new string[]
    {
        "The license issue should be resolved before placement",
        "Continue with placement",
        "Ignore the expiration",
        "Ask the client to approve it"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is attention to detail especially important in healthcare recruiting?",
    options = new string[]
    {
        "Small errors can have significant compliance consequences",
        "It improves advertising",
        "It increases office productivity",
        "It reduces sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should healthcare recruiters understand licensing requirements?",
    options = new string[]
    {
        "Different roles may require different professional qualifications",
        "To calculate payroll",
        "To assign office equipment",
        "To manage benefits"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the primary purpose of verifying professional licenses?",
    options = new string[]
    {
        "To ensure candidates are legally qualified to practice",
        "To increase compensation",
        "To shorten interviews",
        "To reduce paperwork"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A recruiter identifies conflicting information in a provider's file. What is the best action?",
    options = new string[]
    {
        "Investigate and resolve the discrepancy before submission",
        "Ignore the difference",
        "Submit the file anyway",
        "Delete the record"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should compliance documentation be updated promptly?",
    options = new string[]
    {
        "To maintain accurate records throughout the hiring process",
        "To reduce emails",
        "To eliminate interviews",
        "To replace CRM software"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which approach best supports regulatory compliance?",
    options = new string[]
    {
        "Following standardized procedures for every candidate",
        "Handling every file differently",
        "Relying on memory",
        "Skipping verification when busy"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should healthcare recruiters maintain confidentiality?",
    options = new string[]
    {
        "Candidate and provider information must be handled professionally and securely",
        "To reduce interviews",
        "To improve advertising",
        "To replace sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What should happen before a provider begins working?",
    options = new string[]
    {
        "All required credentialing requirements should be completed",
        "Payroll should be processed first",
        "Marketing materials should be created",
        "Equipment should be assigned"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is consistency important in credentialing?",
    options = new string[]
    {
        "It helps ensure every provider meets the same compliance standards",
        "It increases applications",
        "It reduces sourcing",
        "It shortens interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A recruiter discovers missing employment verification. What should be done?",
    options = new string[]
    {
        "Obtain the verification before completing the file",
        "Ignore it",
        "Close the position",
        "Ask the candidate to start work immediately"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one purpose of compliance documentation?",
    options = new string[]
    {
        "To demonstrate that required verification steps have been completed",
        "To calculate bonuses",
        "To manage office inventory",
        "To reduce hiring"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the overall objective of healthcare recruiting compliance?",
    options = new string[]
    {
        "Place qualified providers while meeting all regulatory and organizational requirements",
        "Fill positions as quickly as possible",
        "Reduce documentation",
        "Eliminate credentialing"
    },
    correctAnswer = 0
},
new Question
{
    level = 5,
    question = "Why should recruiters verify a provider's work history before placement?",
    options = new string[]
    {
        "To confirm the provider meets experience requirements",
        "To calculate compensation",
        "To assign office equipment",
        "To determine vacation time"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of primary source verification?",
    options = new string[]
    {
        "To confirm credentials directly with the issuing organization",
        "To review social media",
        "To process payroll",
        "To complete onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "If a provider's license expires before their start date, what should the recruiter do?",
    options = new string[]
    {
        "Pause the placement until the license is active",
        "Ignore the expiration",
        "Ask the client to decide",
        "Continue onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should healthcare recruiters document every verification they complete?",
    options = new string[]
    {
        "To create an auditable compliance record",
        "To increase marketing",
        "To shorten interviews",
        "To reduce candidate communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "During credentialing, why is consistency important across every provider file?",
    options = new string[]
    {
        "Every candidate should be evaluated using the same compliance standards",
        "To reduce paperwork",
        "To improve advertising",
        "To increase salaries"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one purpose of conducting internal compliance audits?",
    options = new string[]
    {
        "To identify missing documentation before problems occur",
        "To hire more recruiters",
        "To process payroll",
        "To advertise services"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A recruiter notices that two documents contain conflicting information. What is the correct action?",
    options = new string[]
    {
        "Resolve the discrepancy before completing the file",
        "Ignore the difference",
        "Remove both documents",
        "Continue the placement"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters avoid assumptions during credential verification?",
    options = new string[]
    {
        "Compliance decisions should be based on verified facts",
        "It reduces interviews",
        "It speeds onboarding",
        "It increases referrals"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the value of maintaining complete provider files?",
    options = new string[]
    {
        "It supports regulatory compliance and future audits",
        "It replaces interviews",
        "It reduces sourcing",
        "It improves marketing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is version control important when managing credentialing documents?",
    options = new string[]
    {
        "It ensures the most current information is being used",
        "It increases compensation",
        "It shortens onboarding",
        "It reduces follow-up"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A provider submits unclear documentation. What should the recruiter do?",
    options = new string[]
    {
        "Request clarification before moving forward",
        "Guess the missing information",
        "Accept the document",
        "Skip verification"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the primary purpose of document tracking during credentialing?",
    options = new string[]
    {
        "To monitor completion of all required compliance items",
        "To process payroll",
        "To manage office supplies",
        "To assign interview times"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters communicate clearly with providers during credentialing?",
    options = new string[]
    {
        "It helps reduce delays and missing documentation",
        "It increases salaries",
        "It eliminates compliance",
        "It replaces onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one benefit of standardized credentialing procedures?",
    options = new string[]
    {
        "Greater consistency across all placements",
        "Faster payroll",
        "Lower marketing costs",
        "Fewer interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters understand client-specific compliance requirements?",
    options = new string[]
    {
        "Different organizations may require different documentation standards",
        "Every client follows identical rules",
        "Compliance is optional",
        "Documentation never changes"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the best response when a provider asks why additional documents are needed?",
    options = new string[]
    {
        "Explain that they are required to complete compliance verification",
        "Tell them it's company policy without explanation",
        "Ignore the question",
        "Cancel the application"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should healthcare recruiters protect confidential provider information?",
    options = new string[]
    {
        "To maintain privacy and comply with professional standards",
        "To reduce sourcing",
        "To shorten interviews",
        "To improve advertising"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of reviewing a completed credentialing file before submission?",
    options = new string[]
    {
        "To confirm nothing has been overlooked",
        "To increase referrals",
        "To calculate payroll",
        "To reduce communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A compliance audit identifies a missing verification. What should happen?",
    options = new string[]
    {
        "Correct the deficiency immediately and document the resolution",
        "Ignore the finding",
        "Close the file",
        "Continue placing providers"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters understand healthcare regulations affecting recruitment?",
    options = new string[]
    {
        "They directly influence hiring and placement decisions",
        "They only affect payroll",
        "They only affect managers",
        "They are unrelated to recruiting"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one advantage of maintaining electronic compliance records?",
    options = new string[]
    {
        "Faster retrieval during audits and reviews",
        "Higher salaries",
        "Fewer candidates",
        "Less communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters verify every required document instead of assuming completeness?",
    options = new string[]
    {
        "Missing items may delay placement or create compliance risks",
        "To increase paperwork",
        "To extend onboarding",
        "To reduce interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A provider reports a recent license update. What should the recruiter do?",
    options = new string[]
    {
        "Obtain the updated documentation before finalizing the file",
        "Ignore the update",
        "Wait until after placement",
        "Ask payroll to verify it"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is careful documentation considered a professional responsibility in healthcare recruiting?",
    options = new string[]
    {
        "Accurate records protect both the organization and the provider",
        "It improves marketing",
        "It replaces interviews",
        "It increases compensation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the overall objective of an effective healthcare compliance process?",
    options = new string[]
    {
        "Ensure every provider is fully qualified, verified, and ready for placement before beginning work",
        "Complete hiring as quickly as possible",
        "Reduce documentation requirements",
        "Eliminate credential reviews"
    },
    correctAnswer = 0
},
new Question
{
    level = 5,
    question = "Why should recruiters verify that every required credential is current rather than simply present?",
    options = new string[]
    {
        "Expired credentials may make a provider ineligible for placement",
        "Older documents are easier to read",
        "Clients prefer newer paperwork",
        "It reduces interview time"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the greatest compliance risk of submitting an incomplete provider file?",
    options = new string[]
    {
        "Delayed placement, audit findings, or regulatory violations",
        "Longer interviews",
        "Lower advertising costs",
        "Reduced office space"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Before scheduling a provider's start date, what should be confirmed?",
    options = new string[]
    {
        "All compliance requirements have been satisfied",
        "Payroll has been processed",
        "Business cards have been printed",
        "Office equipment is ready"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should credential expiration dates be monitored continuously?",
    options = new string[]
    {
        "Credentials may expire before or during placement",
        "To simplify payroll",
        "To reduce interviews",
        "To shorten onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which action best demonstrates compliance ownership?",
    options = new string[]
    {
        "Identifying and resolving missing documentation before submission",
        "Waiting for someone else to discover the issue",
        "Ignoring minor discrepancies",
        "Assuming previous recruiters verified everything"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters avoid bypassing established credentialing procedures?",
    options = new string[]
    {
        "Consistent procedures reduce organizational risk",
        "They increase paperwork",
        "They reduce candidate quality",
        "They improve marketing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the benefit of completing a final compliance review before placement?",
    options = new string[]
    {
        "It provides one last opportunity to identify deficiencies",
        "It speeds payroll",
        "It replaces background checks",
        "It eliminates onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A client requests a provider urgently, but documentation is incomplete. What should the recruiter do?",
    options = new string[]
    {
        "Explain the compliance requirements and complete verification before placement",
        "Skip verification because the client requested urgency",
        "Allow the provider to begin immediately",
        "Ask the provider to submit documents later"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should every verification step be documented?",
    options = new string[]
    {
        "It demonstrates compliance if the file is audited later",
        "It increases referrals",
        "It improves recruiting speed",
        "It replaces communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of maintaining standardized credentialing files?",
    options = new string[]
    {
        "To make reviews consistent and easier to audit",
        "To shorten interviews",
        "To reduce hiring",
        "To increase marketing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters understand healthcare accreditation standards?",
    options = new string[]
    {
        "They influence provider qualification requirements",
        "They determine salaries",
        "They replace interviews",
        "They manage payroll"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A provider changes their legal name during credentialing. What should happen?",
    options = new string[]
    {
        "Update and verify all affected documentation before placement",
        "Ignore the change",
        "Wait until after placement",
        "Create a new application without verification"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters compare information across multiple documents?",
    options = new string[]
    {
        "To identify inconsistencies before submission",
        "To increase paperwork",
        "To shorten credentialing",
        "To improve advertising"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which situation requires immediate follow-up from the recruiter?",
    options = new string[]
    {
        "A required verification cannot be confirmed",
        "A candidate asks about parking",
        "An interview ends early",
        "Payroll is delayed"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of maintaining an audit-ready provider file?",
    options = new string[]
    {
        "To demonstrate that all compliance requirements have been completed",
        "To increase referrals",
        "To reduce interviews",
        "To simplify payroll"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters understand the organization's compliance policies instead of relying on memory?",
    options = new string[]
    {
        "Policies provide standardized procedures for every placement",
        "Memory is less professional",
        "Policies reduce advertising",
        "Policies replace sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which recruiter best protects organizational compliance?",
    options = new string[]
    {
        "One who verifies every required document before recommending placement",
        "One who relies on assumptions",
        "One who prioritizes speed over accuracy",
        "One who skips final reviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters communicate documentation deadlines clearly to providers?",
    options = new string[]
    {
        "Timely submissions help prevent placement delays",
        "To increase marketing",
        "To reduce interviews",
        "To eliminate credentialing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What should happen if a provider submits an unreadable license copy?",
    options = new string[]
    {
        "Request a clear replacement before continuing",
        "Accept the copy anyway",
        "Ignore the issue",
        "Ask payroll to review it"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is document quality important during compliance reviews?",
    options = new string[]
    {
        "Poor-quality documents may prevent proper verification",
        "It improves recruiting",
        "It increases compensation",
        "It shortens interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one purpose of maintaining detailed compliance notes?",
    options = new string[]
    {
        "They explain actions taken during credentialing if questions arise later",
        "They replace provider files",
        "They increase advertising",
        "They reduce sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters remain objective during compliance reviews?",
    options = new string[]
    {
        "Every provider should be evaluated using the same standards",
        "Experienced providers require fewer reviews",
        "Compliance varies by recruiter",
        "Personal opinions improve hiring"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the best approach when compliance requirements change?",
    options = new string[]
    {
        "Update the recruiting process immediately and follow the new standards",
        "Continue using the previous process",
        "Wait until the next audit",
        "Let providers decide"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should healthcare recruiters think proactively instead of reactively?",
    options = new string[]
    {
        "Identifying issues early prevents delays and compliance failures",
        "It reduces communication",
        "It replaces credentialing",
        "It shortens interviews"
    },
    correctAnswer = 0
},
new Question
{
    level = 5,
    question = "What is the hallmark of an excellent healthcare recruiter?",
    options = new string[]
    {
        "Balancing speed with accuracy while protecting compliance and patient safety",
        "Filling positions as quickly as possible",
        "Completing the fewest documents",
        "Delegating all compliance work"
    },
    correctAnswer = 0
},
new Question
{
    level = 5,
    question = "A provider has excellent experience but one required document is missing. What should the recruiter do?",
    options = new string[]
    {
        "Obtain the missing document before submitting the provider",
        "Submit the provider immediately",
        "Ask the client to overlook it",
        "Delete the application"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should healthcare recruiters understand the difference between \"complete\" and \"verified\" documentation?",
    options = new string[]
    {
        "Documents can be present but still require validation",
        "They mean the same thing",
        "Verification only applies to managers",
        "Complete files never require review"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of performing a final quality review before submitting a provider?",
    options = new string[]
    {
        "To ensure the file is accurate, complete, and compliant",
        "To schedule payroll",
        "To shorten onboarding",
        "To assign office equipment"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A recruiter notices a provider's application contains conflicting employment dates. What is the best action?",
    options = new string[]
    {
        "Clarify the discrepancy before moving forward",
        "Ignore the difference",
        "Submit the application anyway",
        "Remove the work history"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters avoid rushing the credentialing process?",
    options = new string[]
    {
        "Small errors can create major compliance issues",
        "It reduces interviews",
        "It increases paperwork",
        "It improves advertising"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which action demonstrates the highest level of compliance awareness?",
    options = new string[]
    {
        "Double-checking every required verification before submission",
        "Completing only the required minimum",
        "Relying on previous recruiters",
        "Skipping final reviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should healthcare recruiters understand each client's onboarding requirements?",
    options = new string[]
    {
        "Organizations often require different documentation and processes",
        "Every client follows identical procedures",
        "It only affects payroll",
        "It only affects managers"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A provider submits documentation after the deadline. What should the recruiter do?",
    options = new string[]
    {
        "Review the documents and determine whether timelines must be adjusted",
        "Reject automatically",
        "Ignore the documents",
        "Submit incomplete records"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is documenting recruiter actions during credentialing important?",
    options = new string[]
    {
        "It creates accountability throughout the compliance process",
        "It increases compensation",
        "It replaces communication",
        "It reduces sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which recruiter is most likely to prevent compliance issues?",
    options = new string[]
    {
        "One who identifies problems before they reach the client",
        "One who works the fastest",
        "One who delegates every review",
        "One who skips documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What should happen if a compliance requirement changes during the recruiting process?",
    options = new string[]
    {
        "Update the file to meet the new requirement before placement",
        "Continue using the old requirements",
        "Wait until after placement",
        "Ignore the update"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters verify every provider using the same process?",
    options = new string[]
    {
        "Standardization promotes fairness and compliance",
        "It increases referrals",
        "It reduces interviews",
        "It improves marketing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of tracking outstanding credentialing items?",
    options = new string[]
    {
        "To ensure every requirement is completed before placement",
        "To reduce payroll",
        "To shorten interviews",
        "To increase advertising"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters communicate proactively with providers during credentialing?",
    options = new string[]
    {
        "Early communication helps prevent avoidable delays",
        "It increases paperwork",
        "It replaces compliance",
        "It reduces hiring quality"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What should a recruiter do if a provider cannot immediately obtain a required document?",
    options = new string[]
    {
        "Explain the requirement and work toward resolving it before placement",
        "Skip the requirement",
        "Submit without it",
        "Close the application immediately"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should healthcare recruiters understand audit expectations?",
    options = new string[]
    {
        "Their documentation may be reviewed long after placement",
        "Audits only apply to managers",
        "Audits are optional",
        "Audits only affect payroll"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which practice best protects a recruiter during a compliance review?",
    options = new string[]
    {
        "Maintaining complete and well-documented provider files",
        "Relying on memory",
        "Keeping verbal notes only",
        "Deleting completed files"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters confirm that provider documentation is legible?",
    options = new string[]
    {
        "Illegible documents may not meet verification standards",
        "It improves marketing",
        "It shortens onboarding",
        "It increases compensation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one advantage of discovering compliance issues early?",
    options = new string[]
    {
        "They can often be corrected before delaying placement",
        "It increases paperwork",
        "It reduces communication",
        "It replaces interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters avoid making exceptions to required compliance procedures?",
    options = new string[]
    {
        "Consistency protects both the organization and the provider",
        "Exceptions improve recruiting",
        "Compliance is optional",
        "Exceptions reduce audits"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A provider asks why so much documentation is required. What is the best response?",
    options = new string[]
    {
        "Explain that healthcare placements require verification to protect patients, providers, and organizations",
        "Tell them it is unnecessary paperwork",
        "Skip the remaining requirements",
        "Ask the client to explain"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the value of performing periodic file reviews during credentialing instead of waiting until the end?",
    options = new string[]
    {
        "Problems are identified earlier and are easier to resolve",
        "It reduces payroll",
        "It eliminates onboarding",
        "It replaces verification"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters remain current on healthcare compliance standards?",
    options = new string[]
    {
        "Regulations and organizational requirements can change over time",
        "Compliance never changes",
        "It only affects executives",
        "It only affects payroll"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which action reflects the mindset of an experienced healthcare recruiter?",
    options = new string[]
    {
        "Prevent compliance issues instead of reacting to them",
        "Focus only on filling positions quickly",
        "Let clients find documentation errors",
        "Skip final quality checks"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the ultimate goal of healthcare recruiting and compliance?",
    options = new string[]
    {
        "Place qualified providers while maintaining the highest standards of accuracy, safety, and regulatory compliance",
        "Hire the largest number of providers",
        "Complete paperwork as quickly as possible",
        "Reduce documentation requirements"
    },
    correctAnswer = 0
},
new Question
{
    level = 5,
    question = "Why should healthcare recruiters treat every provider file as if it will be audited?",
    options = new string[]
    {
        "It promotes complete and accurate documentation every time",
        "It speeds up hiring",
        "It reduces interviews",
        "It improves marketing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which recruiter best protects patient safety?",
    options = new string[]
    {
        "One who refuses to bypass compliance requirements",
        "One who prioritizes speed above all else",
        "One who submits incomplete files",
        "One who ignores discrepancies"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of reviewing compliance trends over time?",
    options = new string[]
    {
        "To identify recurring problems and improve processes",
        "To reduce payroll",
        "To eliminate interviews",
        "To increase advertising"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A provider submits all required documents, but one appears altered. What should the recruiter do?",
    options = new string[]
    {
        "Verify the document before moving forward",
        "Accept it because the file is complete",
        "Ignore the concern",
        "Replace the document without asking"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters understand the reason behind each compliance requirement?",
    options = new string[]
    {
        "Understanding improves decision-making and reduces errors",
        "Requirements never change",
        "It reduces documentation",
        "It increases referrals"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one sign of a high-quality credentialing process?",
    options = new string[]
    {
        "Every verification can be traced and supported by documentation",
        "The process is completed quickly",
        "Few documents are collected",
        "Files contain minimal notes"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters maintain professionalism when requesting additional documents?",
    options = new string[]
    {
        "Providers are more likely to cooperate when communication is respectful and clear",
        "It shortens interviews",
        "It replaces verification",
        "It eliminates delays"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which action demonstrates strong compliance judgment?",
    options = new string[]
    {
        "Escalating uncertain situations instead of making assumptions",
        "Guessing based on experience",
        "Ignoring small inconsistencies",
        "Letting the client decide everything"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should compliance processes be documented instead of relying on verbal instructions?",
    options = new string[]
    {
        "Written processes improve consistency and accountability",
        "Verbal instructions are always enough",
        "Documentation is optional",
        "It reduces recruiting"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What should recruiters do when organizational compliance policies are updated?",
    options = new string[]
    {
        "Learn and implement the changes immediately",
        "Continue using the old process",
        "Wait until the next audit",
        "Let managers handle it"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is file organization important during external audits?",
    options = new string[]
    {
        "Auditors must be able to review documentation efficiently",
        "It increases salaries",
        "It reduces interviews",
        "It improves marketing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one responsibility of a compliance-minded recruiter?",
    options = new string[]
    {
        "Prevent problems before they affect clients or providers",
        "Focus only on hiring speed",
        "Delegate every review",
        "Ignore administrative tasks"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters avoid submitting files with unresolved questions?",
    options = new string[]
    {
        "Unresolved issues create unnecessary compliance risk",
        "It increases paperwork",
        "It improves onboarding",
        "It reduces sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "A provider asks to begin work before verification is complete. What is the best response?",
    options = new string[]
    {
        "Explain that compliance must be completed before placement",
        "Approve the request",
        "Let the client decide",
        "Ignore the request"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is attention to detail considered a competitive advantage in healthcare recruiting?",
    options = new string[]
    {
        "Accurate work reduces errors, delays, and compliance findings",
        "It increases advertising",
        "It shortens interviews",
        "It eliminates onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the benefit of reviewing completed placements for compliance lessons learned?",
    options = new string[]
    {
        "It helps improve future recruiting processes",
        "It replaces credentialing",
        "It reduces documentation",
        "It increases referrals"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which practice best supports continuous compliance improvement?",
    options = new string[]
    {
        "Reviewing recurring errors and strengthening procedures",
        "Ignoring minor issues",
        "Waiting for audits",
        "Changing processes randomly"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters communicate potential compliance risks to leadership early?",
    options = new string[]
    {
        "Early action prevents larger organizational problems",
        "Leadership does not need to know",
        "It increases paperwork",
        "It delays hiring"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of documenting corrective actions after discovering an error?",
    options = new string[]
    {
        "To demonstrate how the issue was resolved and prevent recurrence",
        "To increase payroll",
        "To reduce interviews",
        "To improve marketing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters maintain a quality-first mindset even during urgent hiring needs?",
    options = new string[]
    {
        "Compliance failures often create greater delays than careful verification",
        "Speed is always more important",
        "Documentation can be completed later",
        "Compliance is optional"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which habit distinguishes experienced healthcare recruiters?",
    options = new string[]
    {
        "They anticipate compliance issues before they become problems",
        "They skip repetitive tasks",
        "They avoid documentation",
        "They rely on memory"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should healthcare recruiting teams review their compliance processes regularly?",
    options = new string[]
    {
        "Continuous improvement strengthens quality and reduces risk",
        "Compliance never changes",
        "Audits are rare",
        "Documentation is permanent"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one benefit of standard operating procedures (SOPs) in healthcare recruiting?",
    options = new string[]
    {
        "They promote consistency regardless of who performs the work",
        "They eliminate training",
        "They replace credentialing",
        "They reduce hiring standards"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which statement best reflects a compliance culture?",
    options = new string[]
    {
        "Doing the right thing even when no one is watching",
        "Working as quickly as possible",
        "Completing only minimum requirements",
        "Waiting for someone else to find problems"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the defining responsibility of a healthcare recruiter working in compliance?",
    options = new string[]
    {
        "Protect patients, providers, clients, and the organization by ensuring every placement meets required standards",
        "Fill positions faster than competitors",
        "Reduce documentation whenever possible",
        "Focus only on candidate experience"
    },
    correctAnswer = 0
},

// =========================
 // LEVEL 5 — Manager
 // =========================

/*new Question{level=5,question="A good manager should?",options=new string[]{"Guide team","Ignore team","Sleep","Create confusion"},correctAnswer=0},
new Question{level=5,question="Managers help teams achieve?",options=new string[]{"Goals","Excuses","Confusion","Arguments"},correctAnswer=0},
new Question{level=5,question="Leadership requires?",options=new string[]{"Responsibility","Carelessness","Fear","Laziness"},correctAnswer=0},
new Question{level=5,question="Managers should communicate?",options=new string[]{"Clearly","Rudely","Aggressively","Silently"},correctAnswer=0},
new Question{level=5,question="Team motivation improves?",options=new string[]{"Productivity","Confusion","Stress","Delays"},correctAnswer=0},
new Question{level=5,question="Delegation means?",options=new string[]{"Assigning tasks","Avoiding work","Ignoring tasks","Creating confusion"},correctAnswer=0},
new Question{level=5,question="Managers should solve?",options=new string[]{"Problems","Nothing","Games","Rumors"},correctAnswer=0},
new Question{level=5,question="A successful manager supports?",options=new string[]{"Employees","Arguments","Delays","Excuses"},correctAnswer=0},
new Question{level=5,question="Meetings should have?",options=new string[]{"Purpose","Confusion","Noise","Randomness"},correctAnswer=0},
new Question{level=5,question="Managers should encourage?",options=new string[]{"Teamwork","Fighting","Ignoring work","Laziness"},correctAnswer=0},
new Question{level=5,question="Good managers listen to?",options=new string[]{"Employees","Nobody","Only themselves","Random people"},correctAnswer=0},
new Question{level=5,question="Planning helps managers?",options=new string[]{"Stay organized","Waste time","Create stress","Avoid work"},correctAnswer=0},
new Question{level=5,question="A manager should handle pressure?",options=new string[]{"Calmly","Angrily","Carelessly","Fearfully"},correctAnswer=0},
new Question{level=5,question="Performance reviews help?",options=new string[]{"Improve employees","Reduce teamwork","Create confusion","Waste time"},correctAnswer=0},
new Question{level=5,question="Managers should set?",options=new string[]{"Clear expectations","Random goals","No goals","Impossible tasks"},correctAnswer=0},
new Question{level=5,question="Conflict resolution means?",options=new string[]{"Solving disagreements","Starting arguments","Ignoring issues","Avoiding people"},correctAnswer=0},
new Question{level=5,question="Managers should be?",options=new string[]{"Professional","Lazy","Rude","Careless"},correctAnswer=0},
new Question{level=5,question="Good leadership builds?",options=new string[]{"Trust","Fear","Confusion","Stress"},correctAnswer=0},
new Question{level=5,question="Managers help improve?",options=new string[]{"Efficiency","Confusion","Mistakes","Delays"},correctAnswer=0},
new Question{level=5,question="Decision-making is important because?",options=new string[]{"Guides team","Creates chaos","Wastes time","Avoids work"},correctAnswer=0},
new Question{level=5,question="Managers should reward?",options=new string[]{"Good performance","Laziness","Delays","Excuses"},correctAnswer=0},
new Question{level=5,question="A motivated team is usually?",options=new string[]{"Productive","Confused","Slow","Disorganized"},correctAnswer=0},
new Question{level=5,question="Managers should adapt to?",options=new string[]{"Challenges","Nothing","Excuses","Complaints"},correctAnswer=0},
new Question{level=5,question="Workplace culture affects?",options=new string[]{"Employee satisfaction","Weather","Music","Coffee"},correctAnswer=0},
new Question{level=5,question="Managers should monitor?",options=new string[]{"Progress","Movies","Sports","Games"},correctAnswer=0},
new Question{level=5,question="Leadership inspires?",options=new string[]{"Employees","Confusion","Arguments","Fear"},correctAnswer=0},
new Question{level=5,question="Managers should respect?",options=new string[]{"Employees","Nobody","Excuses","Mistakes"},correctAnswer=0},
new Question{level=5,question="Good communication prevents?",options=new string[]{"Misunderstanding","Success","Focus","Planning"},correctAnswer=0},
new Question{level=5,question="Managers should encourage learning?",options=new string[]{"Yes","No","Rarely","Never"},correctAnswer=0},
new Question{level=5,question="A strong manager creates?",options=new string[]{"Successful teams","Confusion","Stress","Failure"},correctAnswer=0},*/
/*new Question
{
    level = 5,
    question = "What is the primary purpose of an Applicant Tracking System (ATS)?",
    options = new string[]
    {
        "Organize and manage candidates throughout the hiring process",
        "Process payroll",
        "Conduct interviews",
        "Create advertisements"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why is a Customer Relationship Management (CRM) system valuable in recruiting?",
    options = new string[]
    {
        "It helps manage long-term relationships with candidates and clients",
        "It replaces credentialing",
        "It processes tax documents",
        "It schedules payroll"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the benefit of documenting recruiting workflows?",
    options = new string[]
    {
        "Consistency and continuous improvement",
        "Fewer interviews",
        "Higher salaries",
        "Less communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should repetitive recruiting tasks be standardized?",
    options = new string[]
    {
        "Standardization reduces errors and improves efficiency",
        "It increases paperwork",
        "It replaces recruiters",
        "It shortens resumes"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of a Standard Operating Procedure (SOP)?",
    options = new string[]
    {
        "To ensure work is performed consistently",
        "To eliminate documentation",
        "To reduce hiring",
        "To replace managers"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiting processes be reviewed regularly?",
    options = new string[]
    {
        "To identify opportunities for improvement",
        "To increase advertising",
        "To reduce compliance",
        "To eliminate interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one advantage of workflow automation?",
    options = new string[]
    {
        "It reduces repetitive manual work while improving consistency",
        "It replaces decision-making",
        "It eliminates recruiters",
        "It reduces candidate quality"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters track key recruiting metrics?",
    options = new string[]
    {
        "Metrics help identify strengths and improvement opportunities",
        "They determine salaries",
        "They replace interviews",
        "They eliminate sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the benefit of maintaining clean databases?",
    options = new string[]
    {
        "Accurate information supports better business decisions",
        "It replaces onboarding",
        "It reduces compliance",
        "It improves advertising"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should duplicate records be removed from recruiting systems?",
    options = new string[]
    {
        "Duplicate data creates confusion and reduces efficiency",
        "It increases marketing",
        "It improves payroll",
        "It shortens interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one purpose of process mapping?",
    options = new string[]
    {
        "To understand and improve workflow efficiency",
        "To calculate compensation",
        "To reduce hiring",
        "To increase referrals"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations identify bottlenecks in recruiting workflows?",
    options = new string[]
    {
        "Bottlenecks slow hiring and reduce efficiency",
        "They increase advertising",
        "They improve onboarding",
        "They replace documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of continuous process improvement?",
    options = new string[]
    {
        "To make systems more efficient over time",
        "To increase paperwork",
        "To reduce communication",
        "To eliminate technology"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiting teams document lessons learned after projects?",
    options = new string[]
    {
        "Future work benefits from previous experience",
        "It replaces ATS software",
        "It increases compensation",
        "It eliminates compliance"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which approach best supports operational excellence?",
    options = new string[]
    {
        "Improving systems instead of repeatedly fixing the same problems",
        "Working harder without changing the process",
        "Ignoring recurring issues",
        "Starting over every time"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should business processes be measured?",
    options = new string[]
    {
        "Performance cannot be improved if it is not measured",
        "Measurement is optional",
        "Processes never change",
        "Metrics only matter to executives"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one purpose of operational dashboards?",
    options = new string[]
    {
        "To monitor important performance indicators",
        "To replace recruiters",
        "To process payroll",
        "To conduct interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters understand the entire hiring workflow instead of only their own tasks?",
    options = new string[]
    {
        "Better understanding improves coordination and problem-solving",
        "It increases salaries",
        "It replaces onboarding",
        "It reduces communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one benefit of reducing unnecessary workflow steps?",
    options = new string[]
    {
        "Faster and more efficient operations",
        "More paperwork",
        "Longer hiring cycles",
        "More meetings"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations document process changes?",
    options = new string[]
    {
        "Everyone should understand the current workflow",
        "It reduces interviews",
        "It replaces CRM software",
        "It increases advertising"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the value of identifying root causes instead of only fixing symptoms?",
    options = new string[]
    {
        "Permanent solutions prevent recurring problems",
        "It speeds payroll",
        "It reduces sourcing",
        "It eliminates documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiting teams regularly review operational performance?",
    options = new string[]
    {
        "Continuous review supports continuous improvement",
        "It replaces audits",
        "It increases paperwork",
        "It shortens interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which professional demonstrates systems thinking?",
    options = new string[]
    {
        "Someone who improves the process, not just the individual task",
        "Someone who works independently without documentation",
        "Someone who ignores recurring issues",
        "Someone who avoids technology"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one purpose of organized documentation systems?",
    options = new string[]
    {
        "They make information easier to locate, review, and maintain",
        "They eliminate recruiters",
        "They reduce hiring",
        "They improve payroll"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the overall objective of operational excellence in recruiting?",
    options = new string[]
    {
        "Build efficient, repeatable systems that consistently produce quality hiring outcomes",
        "Fill jobs as quickly as possible",
        "Reduce documentation",
        "Eliminate workflows"
    },
    correctAnswer = 0
},
new Question
{
    level = 5,
    question = "What is the primary purpose of identifying a bottleneck in a workflow?",
    options = new string[]
    {
        "To improve the overall efficiency of the process",
        "To hire more recruiters",
        "To increase paperwork",
        "To reduce interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should repetitive operational problems be analyzed instead of repeatedly corrected?",
    options = new string[]
    {
        "Identifying the root cause prevents the problem from recurring",
        "Repetition improves quality",
        "It increases productivity automatically",
        "Problems eventually disappear on their own"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations document process changes?",
    options = new string[]
    {
        "So every team member follows the same updated procedure",
        "To increase documentation",
        "To reduce communication",
        "To eliminate training"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one advantage of measuring recruiting performance over time?",
    options = new string[]
    {
        "Trends become visible, allowing better decision-making",
        "It replaces interviews",
        "It eliminates ATS systems",
        "It reduces sourcing"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should operational reports be reviewed regularly?",
    options = new string[]
    {
        "Reports help identify opportunities for improvement",
        "Reports only serve management",
        "Reports replace meetings",
        "Reports eliminate documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the benefit of reducing unnecessary approval steps?",
    options = new string[]
    {
        "Faster workflows without sacrificing quality",
        "Fewer candidates",
        "Lower compliance",
        "Less documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which approach best improves operational consistency?",
    options = new string[]
    {
        "Standardizing recurring processes",
        "Allowing everyone to use different methods",
        "Eliminating documentation",
        "Avoiding procedures"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recruiters understand how their work affects downstream departments?",
    options = new string[]
    {
        "One team's output becomes another team's input",
        "Departments operate independently",
        "It only affects managers",
        "It has no operational impact"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of workflow documentation?",
    options = new string[]
    {
        "To make processes repeatable and trainable",
        "To increase paperwork",
        "To reduce hiring",
        "To replace management"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations periodically evaluate existing workflows?",
    options = new string[]
    {
        "Business needs and technology continue to change",
        "Workflows never change",
        "Reviews waste time",
        "Processes improve automatically"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one characteristic of an efficient business process?",
    options = new string[]
    {
        "It produces consistent results with minimal waste",
        "It contains many approval steps",
        "It depends on one employee",
        "It changes daily"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recurring manual tasks be evaluated for automation?",
    options = new string[]
    {
        "Automation improves consistency and saves time",
        "Automation replaces decision-making",
        "Automation eliminates quality",
        "Automation reduces hiring standards"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of establishing operational metrics?",
    options = new string[]
    {
        "To objectively evaluate performance",
        "To eliminate meetings",
        "To reduce compliance",
        "To increase referrals"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should operational decisions rely on data instead of assumptions?",
    options = new string[]
    {
        "Data supports more reliable decision-making",
        "Assumptions are faster",
        "Experience eliminates data",
        "Data is only for executives"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one purpose of maintaining organized digital records?",
    options = new string[]
    {
        "Information can be located quickly when needed",
        "It reduces interviews",
        "It replaces ATS software",
        "It increases payroll"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations identify duplicate work activities?",
    options = new string[]
    {
        "Eliminating duplication improves efficiency",
        "Duplication improves quality",
        "It increases documentation",
        "It shortens interviews"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one benefit of creating process flow diagrams?",
    options = new string[]
    {
        "They help visualize opportunities for improvement",
        "They replace SOPs",
        "They eliminate documentation",
        "They increase recruiting"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should process improvements be tested before full implementation?",
    options = new string[]
    {
        "Testing helps identify unintended consequences",
        "Every improvement works immediately",
        "Testing wastes time",
        "Employees prefer surprises"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of operational accountability?",
    options = new string[]
    {
        "Ensure responsibilities are clearly assigned and completed",
        "Increase paperwork",
        "Reduce communication",
        "Eliminate supervision"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should managers monitor workflow performance after implementing changes?",
    options = new string[]
    {
        "To confirm the improvements actually produced better results",
        "Changes never require review",
        "Monitoring reduces productivity",
        "Reviews are only needed annually"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one sign of a healthy operational system?",
    options = new string[]
    {
        "Problems are identified and corrected before they become recurring issues",
        "Employees memorize every process",
        "Documentation is unnecessary",
        "Decisions are made without data"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations encourage employees to recommend process improvements?",
    options = new string[]
    {
        "Frontline employees often identify practical solutions",
        "Improvements should come only from executives",
        "Employees should never change processes",
        "Suggestions increase confusion"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of maintaining process documentation during employee turnover?",
    options = new string[]
    {
        "New employees can continue operations with minimal disruption",
        "Documentation becomes unnecessary",
        "Turnover improves efficiency",
        "Training is no longer needed"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should businesses balance efficiency with quality?",
    options = new string[]
    {
        "Faster processes are valuable only if quality is maintained",
        "Speed is always more important",
        "Quality only matters during audits",
        "Efficiency eliminates quality concerns"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the primary objective of systems thinking in business operations?",
    options = new string[]
    {
        "Improve the performance of the entire process rather than individual tasks",
        "Focus only on individual performance",
        "Eliminate documentation",
        "Reduce communication"
    },
    correctAnswer = 0
},
new Question
{
    level = 5,
    question = "Why should managers establish Key Performance Indicators (KPIs)?",
    options = new string[]
    {
        "To measure whether business objectives are being achieved",
        "To reduce hiring",
        "To replace SOPs",
        "To eliminate reporting"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the primary purpose of a business dashboard?",
    options = new string[]
    {
        "To display important operational metrics in one place",
        "To schedule interviews",
        "To process payroll",
        "To replace CRM software"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should leaders monitor trends instead of isolated results?",
    options = new string[]
    {
        "Trends reveal long-term performance patterns",
        "Single results tell the complete story",
        "Trends are only for executives",
        "Trends replace audits"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the benefit of forecasting workload?",
    options = new string[]
    {
        "Resources can be planned before demand increases",
        "It eliminates hiring",
        "It reduces documentation",
        "It replaces reporting"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should operational decisions be supported by measurable data?",
    options = new string[]
    {
        "Data reduces subjective decision-making",
        "Opinions are always more accurate",
        "Data only matters during audits",
        "Experience eliminates measurement"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of capacity planning?",
    options = new string[]
    {
        "To ensure resources can meet operational demand",
        "To increase advertising",
        "To replace recruiting",
        "To shorten onboarding"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations compare actual performance against goals?",
    options = new string[]
    {
        "Performance gaps can be identified and corrected",
        "Goals never change",
        "Reports replace improvement",
        "It reduces meetings"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Which practice best supports operational accountability?",
    options = new string[]
    {
        "Clearly assigning ownership for responsibilities",
        "Sharing every responsibility equally",
        "Avoiding deadlines",
        "Eliminating reporting"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations prioritize high-impact improvements first?",
    options = new string[]
    {
        "They produce the greatest operational benefit",
        "Small improvements are always better",
        "Improvements should be random",
        "Every improvement has identical value"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the value of measuring cycle time within a process?",
    options = new string[]
    {
        "It identifies delays and opportunities to improve efficiency",
        "It replaces quality reviews",
        "It reduces compliance",
        "It eliminates documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should managers regularly review workload distribution?",
    options = new string[]
    {
        "Balanced workloads improve productivity and reduce bottlenecks",
        "Employees should manage themselves",
        "Workloads never change",
        "Productivity is unrelated to workload"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one benefit of visual workflow tracking?",
    options = new string[]
    {
        "Teams can quickly identify work status and delays",
        "It replaces meetings",
        "It reduces communication",
        "It eliminates dashboards"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations identify non-value-added activities?",
    options = new string[]
    {
        "Eliminating unnecessary work improves efficiency",
        "Extra work increases quality",
        "Every activity creates equal value",
        "Waste improves productivity"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of performance benchmarking?",
    options = new string[]
    {
        "To compare results against established standards or best practices",
        "To reduce hiring",
        "To eliminate reporting",
        "To replace KPIs"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recurring operational errors be analyzed collectively?",
    options = new string[]
    {
        "Patterns reveal underlying system problems",
        "Every error is unrelated",
        "Errors should be ignored",
        "Only managers should review them"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one purpose of operational forecasting?",
    options = new string[]
    {
        "To prepare for future business demands",
        "To replace planning",
        "To eliminate reporting",
        "To reduce communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations maintain documented business rules?",
    options = new string[]
    {
        "Consistent decisions reduce confusion and operational risk",
        "Rules limit productivity",
        "Documentation replaces leadership",
        "Employees should interpret rules individually"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the advantage of monitoring workflow completion rates?",
    options = new string[]
    {
        "It helps identify performance issues before they become major problems",
        "It replaces audits",
        "It increases paperwork",
        "It eliminates meetings"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should leaders distinguish between urgent work and important work?",
    options = new string[]
    {
        "Important work often creates greater long-term business value",
        "Urgent work is always more valuable",
        "They are identical",
        "Priorities should never change"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of workload prioritization?",
    options = new string[]
    {
        "Ensure the most important work receives attention first",
        "Complete the easiest tasks first",
        "Eliminate planning",
        "Increase documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations establish quality standards?",
    options = new string[]
    {
        "Clear expectations improve consistency across teams",
        "Standards reduce productivity",
        "Every employee should decide independently",
        "Standards eliminate innovation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one benefit of reviewing completed projects?",
    options = new string[]
    {
        "Lessons learned improve future performance",
        "Projects should never be reviewed",
        "Reviews waste time",
        "Every project is unique"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should operational risks be identified early?",
    options = new string[]
    {
        "Preventive action is usually less costly than corrective action",
        "Risks disappear naturally",
        "Risks only affect executives",
        "Risk management reduces productivity"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one characteristic of a mature operational system?",
    options = new string[]
    {
        "Processes continue to improve through regular evaluation",
        "Processes never change",
        "Improvement only happens during audits",
        "Documentation is no longer needed"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the primary objective of operational leadership?",
    options = new string[]
    {
        "Build systems that consistently produce reliable, measurable results",
        "Solve every problem personally",
        "Eliminate documentation",
        "Focus only on daily tasks"
    },
    correctAnswer = 0
},
new Question
{
    level = 5,
    question = "What is the primary purpose of operational governance?",
    options = new string[]
    {
        "To ensure business processes follow established standards and objectives",
        "To increase hiring",
        "To replace documentation",
        "To eliminate meetings"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations periodically review Standard Operating Procedures (SOPs)?",
    options = new string[]
    {
        "To ensure they remain accurate and relevant as the business evolves",
        "SOPs never change",
        "Reviews reduce productivity",
        "Employees rarely use SOPs"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one benefit of cross-training employees?",
    options = new string[]
    {
        "Operations continue smoothly when team members are unavailable",
        "It eliminates hiring",
        "It replaces managers",
        "It reduces documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should operational decisions consider long-term impact instead of only short-term results?",
    options = new string[]
    {
        "Sustainable improvements create greater organizational value",
        "Short-term decisions are always better",
        "Long-term planning delays work",
        "Future planning is unnecessary"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of business continuity planning?",
    options = new string[]
    {
        "To maintain essential operations during unexpected disruptions",
        "To increase advertising",
        "To replace recruiting",
        "To improve payroll"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations document operational risks?",
    options = new string[]
    {
        "Risks can be monitored and mitigated before they become major problems",
        "Documentation increases risk",
        "Risks cannot be managed",
        "Only executives need to know risks"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one advantage of delegating operational responsibilities appropriately?",
    options = new string[]
    {
        "Work is completed more efficiently while developing team capability",
        "Managers lose control",
        "It increases paperwork",
        "It reduces accountability"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should leaders evaluate the effectiveness of operational changes after implementation?",
    options = new string[]
    {
        "To determine whether the desired improvements were achieved",
        "Every change is automatically successful",
        "Evaluation wastes time",
        "Reviews are only needed annually"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of documenting organizational knowledge?",
    options = new string[]
    {
        "Critical knowledge remains available even when employees leave",
        "It replaces training",
        "It reduces hiring",
        "It eliminates SOPs"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should recurring operational issues be prioritized over isolated incidents?",
    options = new string[]
    {
        "Recurring problems often indicate weaknesses in the underlying system",
        "Individual issues are always more important",
        "Recurring issues resolve themselves",
        "They only affect management"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one benefit of creating scalable business processes?",
    options = new string[]
    {
        "The organization can grow without redesigning every workflow",
        "Growth eliminates documentation",
        "Scaling reduces quality",
        "Small systems are always better"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations define process ownership?",
    options = new string[]
    {
        "Clear ownership improves accountability and decision-making",
        "Ownership creates confusion",
        "Everyone should own every process",
        "Ownership reduces teamwork"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of periodic internal process reviews?",
    options = new string[]
    {
        "To identify opportunities for operational improvement",
        "To replace audits",
        "To eliminate reporting",
        "To reduce meetings"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should operational leaders encourage continuous learning?",
    options = new string[]
    {
        "Better knowledge produces stronger business decisions",
        "Learning slows productivity",
        "Experience never changes",
        "Training replaces leadership"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one characteristic of a resilient operational system?",
    options = new string[]
    {
        "It adapts effectively to change without losing performance",
        "It never changes",
        "It depends on one employee",
        "It avoids documentation"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations establish escalation procedures?",
    options = new string[]
    {
        "Significant issues are addressed by the appropriate decision-makers",
        "Escalation delays work",
        "Every employee should solve every issue",
        "Escalation replaces communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of monitoring operational compliance?",
    options = new string[]
    {
        "To confirm processes continue to follow organizational standards",
        "To increase hiring",
        "To replace dashboards",
        "To reduce reporting"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should operational improvements align with business objectives?",
    options = new string[]
    {
        "Improvements should support the organization's strategic goals",
        "Every improvement has equal value",
        "Goals rarely matter",
        "Objectives limit creativity"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one benefit of conducting post-implementation reviews?",
    options = new string[]
    {
        "Organizations learn what worked well and what should improve next time",
        "Reviews eliminate mistakes",
        "Reviews replace planning",
        "Reviews reduce accountability"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should leaders encourage process innovation?",
    options = new string[]
    {
        "Better methods improve efficiency, quality, and organizational performance",
        "Innovation increases risk only",
        "Existing processes should never change",
        "Innovation replaces compliance"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the purpose of operational transparency?",
    options = new string[]
    {
        "Teams make better decisions when information is accessible and understood",
        "Transparency reduces productivity",
        "Information should remain isolated",
        "Transparency replaces leadership"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should organizations prepare succession plans for critical roles?",
    options = new string[]
    {
        "Business operations continue when key personnel change",
        "Succession planning is only for executives",
        "Employees never leave",
        "It replaces recruiting"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is one hallmark of operational excellence?",
    options = new string[]
    {
        "Reliable, repeatable processes that consistently produce quality outcomes",
        "Completing work as quickly as possible",
        "Eliminating documentation",
        "Minimizing communication"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "Why should leaders evaluate both efficiency and effectiveness?",
    options = new string[]
    {
        "A fast process has little value if it fails to achieve the desired outcome",
        "Speed is always the only goal",
        "Effectiveness is difficult to measure",
        "Efficiency replaces quality"
    },
    correctAnswer = 0
},

new Question
{
    level = 5,
    question = "What is the ultimate objective of systems-based operational leadership?",
    options = new string[]
    {
        "Design, improve, and sustain business systems that consistently deliver measurable results",
        "Perform every operational task personally",
        "Eliminate all business procedures",
        "Focus only on short-term performance"
    },
    correctAnswer = 0
},*/


// =========================
 // LEVEL 6 — Strategist
 // =========================

/*new Question{level=6,question="A strategist focuses on?",options=new string[]{"Long term planning","Random actions","Luck only","Avoiding goals"},correctAnswer=0},
new Question{level=6,question="Strategies help businesses?",options=new string[]{"Achieve goals","Waste time","Create confusion","Avoid planning"},correctAnswer=0},
new Question{level=6,question="Strategic thinking involves?",options=new string[]{"Analyzing future","Ignoring risks","Guessing","Avoiding work"},correctAnswer=0},
new Question{level=6,question="A strategist studies?",options=new string[]{"Market trends","Movies","Games","Weather only"},correctAnswer=0},
new Question{level=6,question="Planning ahead reduces?",options=new string[]{"Risk","Focus","Success","Productivity"},correctAnswer=0},
new Question{level=6,question="Business strategies should be?",options=new string[]{"Flexible","Rigid always","Random","Confusing"},correctAnswer=0},
new Question{level=6,question="A strategist helps companies?",options=new string[]{"Grow","Shrink","Fail","Stop working"},correctAnswer=0},
new Question{level=6,question="SWOT analysis examines?",options=new string[]{"Strengths and weaknesses","Music","Movies","Sports"},correctAnswer=0},
new Question{level=6,question="Strategists often analyze?",options=new string[]{"Competition","Nothing","Games","Food"},correctAnswer=0},
new Question{level=6,question="Long-term goals require?",options=new string[]{"Planning","Guessing","Avoidance","Confusion"},correctAnswer=0},
new Question{level=6,question="Data helps strategists make?",options=new string[]{"Decisions","Excuses","Confusion","Arguments"},correctAnswer=0},
new Question{level=6,question="Risk management helps?",options=new string[]{"Prevent problems","Create problems","Waste money","Reduce focus"},correctAnswer=0},
new Question{level=6,question="Strategic plans should align with?",options=new string[]{"Company goals","Random ideas","Rumors","Excuses"},correctAnswer=0},
new Question{level=6,question="Innovation helps companies?",options=new string[]{"Stay competitive","Fail","Slow down","Avoid growth"},correctAnswer=0},
new Question{level=6,question="Strategists should be?",options=new string[]{"Analytical","Careless","Lazy","Unfocused"},correctAnswer=0},
new Question{level=6,question="Research helps improve?",options=new string[]{"Decision making","Confusion","Mistakes","Delays"},correctAnswer=0},
new Question{level=6,question="A strategy without goals is?",options=new string[]{"Ineffective","Perfect","Amazing","Useful"},correctAnswer=0},
new Question{level=6,question="Strategists often predict?",options=new string[]{"Future trends","Movies","Songs","Games"},correctAnswer=0},
new Question{level=6,question="Competitive advantage means?",options=new string[]{"Business strength","Weakness","Problem","Mistake"},correctAnswer=0},
new Question{level=6,question="Strategic planning requires?",options=new string[]{"Vision","Confusion","Excuses","Luck"},correctAnswer=0},
new Question{level=6,question="Market research helps understand?",options=new string[]{"Customers","Weather","Sports","Movies"},correctAnswer=0},
new Question{level=6,question="Good strategies increase?",options=new string[]{"Success","Confusion","Stress","Failure"},correctAnswer=0},
new Question{level=6,question="Strategists evaluate?",options=new string[]{"Opportunities","Games","Coffee","Memes"},correctAnswer=0},
new Question{level=6,question="A business vision describes?",options=new string[]{"Future goals","Lunch menu","Office games","Music"},correctAnswer=0},
new Question{level=6,question="Strategic decisions affect?",options=new string[]{"Company direction","Nothing","Movies","Weather"},correctAnswer=0},
new Question{level=6,question="Problem-solving is important for?",options=new string[]{"Strategists","Gamers","Drivers","Singers"},correctAnswer=0},
new Question{level=6,question="Strategists should monitor?",options=new string[]{"Performance","Memes","Games","Songs"},correctAnswer=0},
new Question{level=6,question="Strategic goals should be?",options=new string[]{"Measurable","Random","Impossible","Hidden"},correctAnswer=0},
new Question{level=6,question="Business growth often needs?",options=new string[]{"Strong strategy","Confusion","Excuses","Luck only"},correctAnswer=0},
new Question{level=6,question="Strategic leadership inspires?",options=new string[]{"Innovation","Fear","Confusion","Stress"},correctAnswer=0},*/
new Question
{
    level = 6,
    question = "What is a CEO's primary responsibility?",
    options = new string[]
    {
        "Manage payroll",
        "Set the organization's strategic direction and ensure long-term success",
        "Approve vacation requests",
        "Supervise every employee"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which decision should a CEO focus on most?",
    options = new string[]
    {
        "Daily operational tasks",
        "Long-term organizational strategy",
        "Office supply purchases",
        "Individual schedules"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What distinguishes a CEO from a manager?",
    options = new string[]
    {
        "The CEO works fewer hours",
        "The CEO focuses on organizational vision and strategy rather than day-to-day supervision",
        "The CEO performs every department's work",
        "The CEO manages payroll"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What is the primary purpose of a company's vision?",
    options = new string[]
    {
        "Increase sales immediately",
        "Provide long-term direction for the organization",
        "Create marketing campaigns",
        "Reduce expenses"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Before entering a new market, what should a CEO evaluate first?",
    options = new string[]
    {
        "Office furniture",
        "Market demand, risks, and strategic alignment",
        "Employee uniforms",
        "Parking availability"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which responsibility cannot be delegated by a CEO?",
    options = new string[]
    {
        "Scheduling meetings",
        "Establishing organizational vision and accountability",
        "Approving office supplies",
        "Monitoring attendance"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "A company has increasing revenue but declining profits. What should concern the CEO most?",
    options = new string[]
    {
        "Website colors",
        "The sustainability of the business model",
        "Employee birthdays",
        "Office decorations"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What is the CEO's role during a major organizational crisis?",
    options = new string[]
    {
        "Wait for department managers",
        "Provide leadership, direction, and timely decision-making",
        "Avoid communication",
        "Delegate every decision"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which quality is most important for an effective CEO?",
    options = new string[]
    {
        "Knowing every technical task",
        "Strategic judgment and decision-making",
        "Completing daily reports",
        "Managing social media"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "A CEO notices one department consistently exceeds expectations. What should be done first?",
    options = new string[]
    {
        "Ignore the results",
        "Identify why it succeeds and determine whether those practices can be replicated",
        "Reduce its budget",
        "Replace the manager"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which leadership approach best promotes innovation?",
    options = new string[]
    {
        "Punish every failure",
        "Encourage calculated risk-taking and continuous learning",
        "Require approval for every idea",
        "Discourage experimentation"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which financial report should every CEO understand?",
    options = new string[]
    {
        "Office inventory",
        "Income Statement, Balance Sheet, and Cash Flow Statement",
        "Attendance Report",
        "Employee Schedule"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Why is cash flow critical to a CEO?",
    options = new string[]
    {
        "It determines office size",
        "A profitable company can still fail if it runs out of cash",
        "It replaces marketing",
        "It improves customer service"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which question should a CEO ask before approving a major investment?",
    options = new string[]
    {
        "Will employees like it?",
        "Will this investment support our long-term strategy and produce measurable value?",
        "Does it look impressive?",
        "Is it popular with competitors?"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What is the greatest responsibility of executive leadership?",
    options = new string[]
    {
        "Solving every employee problem",
        "Building an organization capable of succeeding without constant executive intervention",
        "Managing payroll",
        "Conducting interviews"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "A CEO spends most of the day solving operational issues. What is the greatest long-term risk?",
    options = new string[]
    {
        "Better communication",
        "The organization becomes dependent on the CEO instead of strong systems",
        "Increased revenue",
        "Improved innovation"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which CEO decision creates the greatest long-term competitive advantage?",
    options = new string[]
    {
        "Lowering prices temporarily",
        "Developing people, systems, and organizational capabilities",
        "Buying expensive equipment",
        "Increasing advertising only"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which metric should matter most to a CEO?",
    options = new string[]
    {
        "Website colors",
        "Performance indicators aligned with strategic objectives",
        "Printer usage",
        "Office temperature"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What is the primary purpose of succession planning?",
    options = new string[]
    {
        "Replace poor employees",
        "Prepare future leaders to ensure organizational continuity",
        "Increase hiring",
        "Reduce salaries"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which CEO mindset supports sustainable growth?",
    options = new string[]
    {
        "Focus only on quarterly profits",
        "Balance short-term performance with long-term organizational health",
        "Avoid innovation",
        "Delay difficult decisions"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What should a CEO do when market conditions change significantly?",
    options = new string[]
    {
        "Continue the same strategy indefinitely",
        "Reevaluate strategy using current data and market intelligence",
        "Ignore competitors",
        "Reduce communication"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which decision demonstrates executive-level thinking?",
    options = new string[]
    {
        "Solving today's complaint",
        "Building systems that prevent future problems across the organization",
        "Monitoring attendance daily",
        "Approving office purchases"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What is the greatest asset of a successful CEO?",
    options = new string[]
    {
        "Personal authority",
        "The ability to build high-performing teams and effective leaders",
        "Company title",
        "Office size"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Why should CEOs encourage data-driven decision-making?",
    options = new string[]
    {
        "It replaces leadership",
        "It reduces bias and improves organizational performance",
        "It eliminates risk completely",
        "It increases paperwork"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which statement best reflects exceptional CEO leadership?",
    options = new string[]
    {
        "A CEO should make every important decision personally.",
        "A CEO creates vision, builds capable leaders, develops scalable systems, and positions the organization for long-term success.",
        "A CEO's job is to solve daily operational issues.",
        "A CEO succeeds by working harder than everyone else."
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "A CEO notices every department is meeting its goals, but the company is still underperforming. What is the MOST likely issue?",
    options = new string[]
    {
        "Employees need more training",
        "Department goals are not aligned with organizational strategy",
        "Marketing is too strong",
        "The company hired too many people"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which question should a CEO ask before launching a new initiative?",
    options = new string[]
    {
        "Is it popular?",
        "Does it support our strategic objectives?",
        "Will it increase meetings?",
        "Is it easy to implement?"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What separates an entrepreneur from a CEO?",
    options = new string[]
    {
        "Entrepreneurs work alone",
        "A CEO scales and leads an organization, while an entrepreneur initially creates the opportunity",
        "CEOs never take risks",
        "Entrepreneurs don't manage people"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "A company is growing rapidly, but employees are confused about priorities. What should the CEO strengthen first?",
    options = new string[]
    {
        "Advertising budget",
        "Organizational communication and strategic alignment",
        "Office design",
        "Hiring freeze"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which decision has the greatest long-term impact on an organization?",
    options = new string[]
    {
        "Office location",
        "Hiring and developing the right leadership team",
        "Furniture purchases",
        "Company uniforms"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "A CEO spends most of the week approving minor decisions. What leadership problem does this indicate?",
    options = new string[]
    {
        "Employees are too productive",
        "Decision-making has not been effectively delegated",
        "Marketing is weak",
        "Sales are declining"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What should a CEO measure before deciding whether to expand operations?",
    options = new string[]
    {
        "Employee birthdays",
        "Capacity, financial performance, and market demand",
        "Parking availability",
        "Website colors"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which leadership habit creates scalable organizations?",
    options = new string[]
    {
        "Solving every problem personally",
        "Building systems that solve problems consistently",
        "Increasing supervision",
        "Centralizing every decision"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What is the CEO's role in company culture?",
    options = new string[]
    {
        "Observe it",
        "Define, reinforce, and model it",
        "Delegate it completely",
        "Ignore it"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "When facing uncertainty, what should guide executive decisions?",
    options = new string[]
    {
        "Public opinion",
        "Data, organizational values, and strategic objectives",
        "Competitor rumors",
        "Personal preference"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which question demonstrates executive thinking?",
    options = new string[]
    {
        "Who is responsible?",
        "Why did the system allow this outcome?",
        "Who should be replaced?",
        "Which department should be blamed?"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Why should CEOs spend time understanding customers?",
    options = new string[]
    {
        "To answer support calls",
        "Customer needs ultimately drive organizational success",
        "To replace sales staff",
        "To reduce marketing"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What is one sign of an organization that is becoming too dependent on its CEO?",
    options = new string[]
    {
        "Strong delegation",
        "Most important decisions cannot move forward without executive approval",
        "Employees solve problems independently",
        "Managers make strategic decisions"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which investment generally provides the greatest long-term return?",
    options = new string[]
    {
        "Luxury office space",
        "Developing people and organizational capabilities",
        "Executive perks",
        "Expensive furniture"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What should a CEO do when performance declines unexpectedly?",
    options = new string[]
    {
        "React immediately without evidence",
        "Investigate the root cause before implementing solutions",
        "Replace managers immediately",
        "Increase meetings"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which leadership principle supports sustainable innovation?",
    options = new string[]
    {
        "Avoid failure completely",
        "Create systems that encourage learning and responsible experimentation",
        "Reject new ideas",
        "Approve only proven methods"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What is the primary purpose of organizational systems?",
    options = new string[]
    {
        "Increase complexity",
        "Allow consistent execution independent of individuals",
        "Reduce accountability",
        "Increase paperwork"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Why should CEOs avoid making decisions based only on intuition?",
    options = new string[]
    {
        "Intuition is always wrong",
        "Strategic decisions should be supported by evidence whenever possible",
        "Data is unnecessary",
        "Employees prefer intuition"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which executive mindset produces stronger organizations?",
    options = new string[]
    {
        "Build around one superstar employee",
        "Build systems that allow average teams to consistently perform at a high level",
        "Depend on individual talent",
        "Centralize expertise"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which responsibility belongs primarily to executive leadership?",
    options = new string[]
    {
        "Managing daily schedules",
        "Allocating organizational resources strategically",
        "Processing payroll",
        "Approving leave requests"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "A company achieves record sales but customer complaints also increase significantly. What should concern the CEO MOST?",
    options = new string[]
    {
        "Marketing budget",
        "Growth may be exceeding operational capacity",
        "Website traffic",
        "Social media followers"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What is the purpose of executive dashboards?",
    options = new string[]
    {
        "Decorate reports",
        "Provide leaders with critical performance indicators for decision-making",
        "Replace financial statements",
        "Train employees"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which CEO decision demonstrates servant leadership?",
    options = new string[]
    {
        "Making every decision personally",
        "Removing barriers so employees can perform at their highest level",
        "Limiting communication",
        "Controlling every process"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "Which statement best describes a scalable business?",
    options = new string[]
    {
        "It grows only by hiring more employees",
        "It can increase performance without proportional increases in complexity or cost",
        "It depends entirely on the founder",
        "It avoids technology"
    },
    correctAnswer = 1
},
new Question
{
    level = 6,
    question = "What is the hallmark of an exceptional CEO?",
    options = new string[]
    {
        "Being the smartest person in every meeting",
        "Building an organization that continues to succeed because of its people, systems, culture, and strategic leadership",
        "Working the longest hours",
        "Personally managing every department"
    },
    correctAnswer = 1
},

// =========================
 // LEVEL 7 — Entrepreneur
 // =========================

/*new Question{level=7,question="Entrepreneurs usually?",options=new string[]{"Take initiative","Avoid risks","Wait forever","Follow others only"},correctAnswer=0},
new Question{level=7,question="Starting a business requires?",options=new string[]{"Planning","Luck only","Avoiding work","Randomness"},correctAnswer=0},
new Question{level=7,question="Entrepreneurs solve?",options=new string[]{"Problems","Nothing","Games","Rumors"},correctAnswer=0},
new Question{level=7,question="Innovation helps entrepreneurs?",options=new string[]{"Stand out","Fail","Avoid growth","Waste money"},correctAnswer=0},
new Question{level=7,question="Risk-taking is often?",options=new string[]{"Part of entrepreneurship","Always bad","Pointless","Avoided completely"},correctAnswer=0},
new Question{level=7,question="A startup is?",options=new string[]{"New business","Old building","Game studio only","Restaurant menu"},correctAnswer=0},
new Question{level=7,question="Entrepreneurs should understand?",options=new string[]{"Customers","Nothing","Random facts","Movies"},correctAnswer=0},
new Question{level=7,question="Business plans help?",options=new string[]{"Guide growth","Create confusion","Waste time","Avoid success"},correctAnswer=0},
new Question{level=7,question="Successful entrepreneurs are often?",options=new string[]{"Persistent","Lazy","Careless","Fearful"},correctAnswer=0},
new Question{level=7,question="Marketing helps businesses?",options=new string[]{"Reach customers","Reduce sales","Cause confusion","Waste money"},correctAnswer=0},
new Question{level=7,question="Entrepreneurs should adapt to?",options=new string[]{"Change","Nothing","Excuses","Complaints"},correctAnswer=0},
new Question{level=7,question="A business idea should solve?",options=new string[]{"A need","Nothing","Sports","Movies"},correctAnswer=0},
new Question{level=7,question="Entrepreneurs often build?",options=new string[]{"Teams","Confusion","Excuses","Arguments"},correctAnswer=0},
new Question{level=7,question="Customer feedback helps?",options=new string[]{"Improve products","Waste time","Reduce quality","Avoid growth"},correctAnswer=0},
new Question{level=7,question="Entrepreneurs should manage?",options=new string[]{"Finances","Nothing","Games","Rumors"},correctAnswer=0},
new Question{level=7,question="Networking helps entrepreneurs?",options=new string[]{"Find opportunities","Waste time","Cause confusion","Avoid work"},correctAnswer=0},
new Question{level=7,question="A successful business usually has?",options=new string[]{"Clear vision","Confusion","No goals","Random plans"},correctAnswer=0},
new Question{level=7,question="Entrepreneurs should learn from?",options=new string[]{"Failures","Nothing","Rumors","Excuses"},correctAnswer=0},
new Question{level=7,question="Business growth requires?",options=new string[]{"Effort","Luck only","Avoidance","Complaints"},correctAnswer=0},
new Question{level=7,question="Entrepreneurs should stay?",options=new string[]{"Motivated","Lazy","Fearful","Negative"},correctAnswer=0},
new Question{level=7,question="A good product provides?",options=new string[]{"Value","Confusion","Stress","Problems"},correctAnswer=0},
new Question{level=7,question="Entrepreneurs often take?",options=new string[]{"Calculated risks","No risks","Random risks","Avoidance"},correctAnswer=0},
new Question{level=7,question="Leadership helps entrepreneurs?",options=new string[]{"Manage teams","Create confusion","Avoid growth","Waste time"},correctAnswer=0},
new Question{level=7,question="Branding helps businesses?",options=new string[]{"Be recognizable","Lose customers","Reduce quality","Avoid marketing"},correctAnswer=0},
new Question{level=7,question="Entrepreneurs should focus on?",options=new string[]{"Solutions","Excuses","Complaints","Avoidance"},correctAnswer=0},
new Question{level=7,question="Investors usually support?",options=new string[]{"Promising ideas","Confusion","Failures","Excuses"},correctAnswer=0},
new Question{level=7,question="Persistence helps entrepreneurs?",options=new string[]{"Overcome challenges","Fail faster","Avoid success","Create confusion"},correctAnswer=0},
new Question{level=7,question="Entrepreneurs should improve?",options=new string[]{"Continuously","Never","Rarely","Randomly"},correctAnswer=0},
new Question{level=7,question="A business mission explains?",options=new string[]{"Purpose","Lunch menu","Music playlist","Office games"},correctAnswer=0},
new Question{level=7,question="Successful entrepreneurs create?",options=new string[]{"Opportunities","Confusion","Stress","Excuses"},correctAnswer=0},*/
new Question
{
    level = 7,
    question = "A company's website traffic increased by 40%, but sales remained unchanged. What is the BEST conclusion?",
    options = new string[]
    {
        "SEO failed",
        "Traffic increased, but visitors are not converting into customers",
        "The website should be removed",
        "More employees are needed"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which metric would BEST help determine where visitors leave the sales process?",
    options = new string[]
    {
        "Screen Resolution",
        "Conversion Funnel Analysis",
        "CPU Speed",
        "RAM Usage"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "A business has a limited marketing budget. Which strategy is MOST likely to provide long-term value?",
    options = new string[]
    {
        "Buying more TV commercials",
        "Investing in SEO and quality content",
        "Purchasing followers",
        "Running one-time ads only"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which business activity should always come before selecting marketing channels?",
    options = new string[]
    {
        "Creating advertisements",
        "Understanding the target audience",
        "Buying software",
        "Hiring designers"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "A customer visits your website three times but never makes a purchase. Which marketing strategy is MOST appropriate?",
    options = new string[]
    {
        "Ignore the visitor",
        "Remarketing with relevant offers",
        "Remove the website",
        "Increase product prices"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which customer behavior suggests high buying intent?",
    options = new string[]
    {
        "Reading general industry news",
        "Searching for specific products with purchasing terms",
        "Browsing unrelated websites",
        "Watching entertainment videos"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Why should businesses regularly review competitor activities?",
    options = new string[]
    {
        "Copy every strategy",
        "Identify market opportunities and changing trends",
        "Eliminate advertising",
        "Reduce customer service"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which digital marketing decision should be influenced MOST by customer behavior data?",
    options = new string[]
    {
        "Office furniture purchases",
        "Content and campaign optimization",
        "Employee parking assignments",
        "Printer selection"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which situation demonstrates effective use of analytics?",
    options = new string[]
    {
        "Ignoring monthly reports",
        "Adjusting campaigns based on measured performance",
        "Advertising randomly",
        "Posting without goals"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "A landing page has a strong conversion rate but receives little traffic. What should the business focus on next?",
    options = new string[]
    {
        "Replace the page",
        "Increase qualified traffic to the existing page",
        "Remove analytics",
        "Reduce advertising"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which business objective is MOST appropriate for measuring digital marketing success?",
    options = new string[]
    {
        "Increase office supplies",
        "Generate qualified leads and conversions",
        "Buy larger computers",
        "Increase printer usage"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Why is customer intent more valuable than website traffic alone?",
    options = new string[]
    {
        "It reduces hosting costs",
        "Intent indicates the likelihood of completing a desired action",
        "It improves processor speed",
        "It replaces SEO"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which action BEST supports continuous improvement?",
    options = new string[]
    {
        "Running identical campaigns indefinitely",
        "Reviewing KPIs after every campaign and making adjustments",
        "Ignoring unsuccessful campaigns",
        "Measuring performance once a year"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which KPI would BEST evaluate customer engagement with website content?",
    options = new string[]
    {
        "CPU Temperature",
        "Average Time on Page",
        "RAM Capacity",
        "Screen Brightness"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "A webpage receives thousands of visits but visitors spend only a few seconds on it. What is the MOST likely issue?",
    options = new string[]
    {
        "Website hosting is too expensive",
        "The content is not meeting visitor expectations",
        "The company has too many products",
        "The internet is too fast"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which marketing principle focuses on delivering the right message to the right audience at the right time?",
    options = new string[]
    {
        "Mass Marketing",
        "Targeted Marketing",
        "Random Advertising",
        "Offline Promotion"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which digital asset is owned entirely by the business?",
    options = new string[]
    {
        "Facebook followers",
        "Google rankings",
        "Company website",
        "Search engine results"
    },
    correctAnswer = 2
},
new Question
{
    level = 7,
    question = "Why is owning your website important?",
    options = new string[]
    {
        "It guarantees sales",
        "The business controls its content, branding, and customer experience",
        "It replaces social media",
        "It eliminates competitors"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which strategy helps build long-term authority in search engines?",
    options = new string[]
    {
        "Duplicate content",
        "Publishing original, valuable content consistently",
        "Buying fake reviews",
        "Keyword stuffing"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Why should businesses avoid keyword stuffing?",
    options = new string[]
    {
        "It increases hosting costs",
        "It creates a poor user experience and can harm search rankings",
        "It improves conversions",
        "It increases website speed"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which action demonstrates customer-focused marketing?",
    options = new string[]
    {
        "Creating campaigns based on assumptions",
        "Developing campaigns around customer needs and problems",
        "Ignoring customer feedback",
        "Promoting every product equally"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "A business notices mobile users leave much faster than desktop users. What should be investigated first?",
    options = new string[]
    {
        "Office internet speed",
        "Mobile website usability and page performance",
        "Accounting software",
        "Employee schedules"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which report would MOST help identify the highest-performing marketing channel?",
    options = new string[]
    {
        "Payroll Summary",
        "Traffic Source Report",
        "Inventory Report",
        "Employee Attendance"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Why should marketers compare campaign performance over time?",
    options = new string[]
    {
        "To increase advertising costs",
        "Identify trends and continuously improve future performance",
        "Reduce analytics",
        "Replace SEO"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which statement BEST reflects successful digital marketing?",
    options = new string[]
    {
        "The campaign with the largest budget always wins.",
        "Successful marketers continuously analyze data, understand customer behavior, and optimize every stage of the customer journey.",
        "More advertisements always produce more sales.",
        "Marketing success depends only on social media."
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "A company repeatedly experiences the same operational problem every month. What should leadership do FIRST?",
    options = new string[]
    {
        "Hire more employees",
        "Create another meeting",
        "Identify the root cause of the recurring problem",
        "Increase overtime"
    },
    correctAnswer = 2
},
new Question
{
    level = 7,
    question = "Which leadership decision creates the greatest long-term value?",
    options = new string[]
    {
        "Solving today's crisis",
        "Building systems that prevent future problems",
        "Working longer hours",
        "Increasing supervision"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Before automating a business process, what should leaders understand first?",
    options = new string[]
    {
        "The software price",
        "How the current process works",
        "The company's logo",
        "Office layout"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which leadership characteristic is most important during organizational change?",
    options = new string[]
    {
        "Secrecy",
        "Clear communication",
        "Micromanagement",
        "Strict control"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Why should organizations document their processes?",
    options = new string[]
    {
        "Increase paperwork",
        "Create consistency and improve scalability",
        "Reduce communication",
        "Slow employees down"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which statement best describes systems thinking?",
    options = new string[]
    {
        "Solving isolated problems",
        "Understanding how different parts of an organization influence one another",
        "Focusing only on finances",
        "Managing one department at a time"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "What is the primary purpose of continuous improvement?",
    options = new string[]
    {
        "Find someone to blame",
        "Make small, ongoing improvements that strengthen performance over time",
        "Eliminate meetings",
        "Reduce training"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which action demonstrates proactive leadership?",
    options = new string[]
    {
        "Waiting for complaints",
        "Identifying risks before they become problems",
        "Ignoring trends",
        "Solving issues only after they occur"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "What is the greatest advantage of standardized workflows?",
    options = new string[]
    {
        "More paperwork",
        "Consistent quality and predictable results",
        "Slower production",
        "Less accountability"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which leadership style generally creates the strongest teams?",
    options = new string[]
    {
        "Fear-based leadership",
        "Micromanagement",
        "Servant leadership",
        "Passive leadership"
    },
    correctAnswer = 2
},
new Question
{
    level = 7,
    question = "A manager solves every problem personally. What is the biggest long-term risk?",
    options = new string[]
    {
        "Better teamwork",
        "The team becomes dependent on one person",
        "Increased innovation",
        "Faster growth"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which behavior best develops future leaders?",
    options = new string[]
    {
        "Withholding responsibility",
        "Delegating meaningful responsibility with coaching",
        "Solving every problem for them",
        "Avoiding feedback"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "What should drive strategic decisions?",
    options = new string[]
    {
        "Personal opinions",
        "Reliable data and organizational goals",
        "Emotions",
        "Competitor rumors"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which business practice best supports innovation?",
    options = new string[]
    {
        "Punishing every mistake",
        "Encouraging experimentation and learning",
        "Rejecting new ideas",
        "Avoiding change"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "What is the primary purpose of Key Performance Indicators (KPIs)?",
    options = new string[]
    {
        "Increase paperwork",
        "Measure progress toward business objectives",
        "Increase meetings",
        "Replace leadership"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "A business grows rapidly but service quality declines. What is the MOST likely cause?",
    options = new string[]
    {
        "Too much advertising",
        "Growth exceeded operational systems",
        "Employees worked too hard",
        "Marketing was successful"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which entrepreneur is MOST likely to succeed long-term?",
    options = new string[]
    {
        "One who chases every opportunity",
        "One who builds repeatable systems and solves real customer problems",
        "One who constantly changes direction",
        "One who ignores feedback"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Why should leaders seek employee feedback before major changes?",
    options = new string[]
    {
        "Delay decisions",
        "Improve adoption and identify operational concerns",
        "Reduce accountability",
        "Eliminate planning"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which question demonstrates executive thinking?",
    options = new string[]
    {
        "Who made the mistake?",
        "What system allowed this problem to occur?",
        "Who should be disciplined?",
        "Which department should be blamed?"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "What is the greatest competitive advantage of a learning organization?",
    options = new string[]
    {
        "Larger budgets",
        "The ability to adapt faster than competitors",
        "More meetings",
        "More managers"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which decision best demonstrates entrepreneurial thinking?",
    options = new string[]
    {
        "Following competitors exactly",
        "Identifying unmet customer needs and creating solutions",
        "Waiting for permission",
        "Avoiding risk completely"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Why should businesses regularly review their processes?",
    options = new string[]
    {
        "Increase documentation",
        "Identify inefficiencies and opportunities for improvement",
        "Reduce customer service",
        "Increase supervision"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which leadership habit builds the strongest organizational culture?",
    options = new string[]
    {
        "Inconsistent expectations",
        "Consistent values, accountability, and communication",
        "Constant policy changes",
        "Limiting employee input"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "What is the primary responsibility of a leader during uncertainty?",
    options = new string[]
    {
        "Pretend everything is normal",
        "Provide direction, make informed decisions, and maintain trust",
        "Delay all decisions",
        "Avoid communication"
    },
    correctAnswer = 1
},
new Question
{
    level = 7,
    question = "Which statement best reflects an effective entrepreneur?",
    options = new string[]
    {
        "Success comes from having the best idea.",
        "Success comes from solving meaningful problems with disciplined execution and continuous improvement.",
        "Growth depends only on funding.",
        "Hard work alone guarantees success."
    },
    correctAnswer = 1
},
    };
}