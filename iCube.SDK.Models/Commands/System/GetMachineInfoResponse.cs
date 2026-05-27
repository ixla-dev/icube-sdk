using System.Xml;

namespace iCube.SDK.Models.Commands.System;

/*
 *<command valid="true"
 * TransportType ="IDXColor"
 * MachineSN="NOTFOUND"
 * MachineType="IDX"
 * SWVersion="0.15.0.0"
 * CameraSN="29615594"
 * CameraType="mvBlueFOX-ML/IGC205C"
 * SensorWidth="2592"
 * SensorHeight="1944"
 * XY ="True"
 * OCR="True"
 * Barcode="True"
 * Edge="True"
 * TransportFirmware="1.3"
 * TransportSerialNumber="A0000/01/23-001"
 * MagneticModule="False"
 * SamLightVer="4.2.5 build 0064 released on 08/12/2023"
 * SamLightPssw="fc27-3538-4d7d-4f41-df4e-4b0e-67a8-231d"
 * LaserFirmware="1.3"
 * LaserSerialNumber="A0635/45/23-001"
 * EncoderContact=""
 * EncoderRFID="" />
 */

public class MachineInfo
{
    public string TransportType { get; set; }
    public string MachineSN { get; set; }
    public string MachineType { get; set; }
    public string SWVersion { get; set; }
    public string CameraSN { get; set; }
    public string CameraType { get; set; }
    public int SensorWidth { get; set; }
    public int SensorHeight { get; set; }
    public bool XY { get; set; }
    public bool OCR { get; set; }
    public bool Barcode { get; set; }
    public bool Edge { get; set; }
    public string TransportFirmware { get; set; }
    public string TransportSerialNumber { get; set; }
    public bool MagneticModule { get; set; }
    public string SamLightVer { get; set; }
    public string SamLightPssw { get; set; }
    public string LaserFirmware { get; set; }
    public string LaserSerialNumber { get; set; }
    public string EncoderContact { get; set; }
    public string EncoderRFID { get; set; }
}

public class GetMachineInfoResponse : MachineResponseBase
{
    public MachineInfo MachineInfo { get; set; } = new();

    public GetMachineInfoResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        MachineInfo = new MachineInfo
        {
            Barcode = reader.GetAttribute("Barcode")?.ToLower() == "true",
            Edge = reader.GetAttribute("Edge")?.ToLower() == "true",
            OCR = reader.GetAttribute("OCR")?.ToLower() == "true",
            XY = reader.GetAttribute("XY")?.ToLower() == "true",
            MagneticModule = reader.GetAttribute("MagneticModule")?.ToLower() == "true",
            CameraSN = reader.GetAttribute("CameraSN") ?? "",
            CameraType = reader.GetAttribute("CameraType") ?? "",
            SensorWidth = int.Parse(reader.GetAttribute("SensorWidth") ?? "0"),
            SensorHeight = int.Parse(reader.GetAttribute("SensorHeight") ?? "0"),
            SWVersion = reader.GetAttribute("SWVersion") ?? "",
            EncoderContact = reader.GetAttribute("EncoderContact") ?? "",
            EncoderRFID = reader.GetAttribute("EncoderRFID") ?? "",
            SamLightVer = reader.GetAttribute("SamLightVer") ?? "",
            SamLightPssw = reader.GetAttribute("SamLightPssw") ?? "",
            LaserFirmware = reader.GetAttribute("LaserFirmware") ?? "",
            LaserSerialNumber = reader.GetAttribute("LaserSerialNumber") ?? "",
            MachineSN = reader.GetAttribute("MachineSN") ?? "",
            MachineType = reader.GetAttribute("MachineType") ?? "",
            TransportFirmware = reader.GetAttribute("TransportFirmware") ?? "",
            TransportSerialNumber = reader.GetAttribute("TransportSerialNumber") ?? "",
            TransportType = reader.GetAttribute("TransportType") ?? ""
        };
    }
}

public class GetMachineInfoCommand : MachineCommand
{
    public GetMachineInfoCommand() : base("getmachineinfo")
    {
    }
}

public class PrintJetDocumentCommand : MachineCommand
{
    public PrintJetDocumentCommand() : base("printjetdocument", true)
    {
    }
}

public class PrintJetDocumentResponse : MachineResponseBase
{
    public PrintJetDocumentResponse(MachineCommand command) : base(command)
    {
    }
}