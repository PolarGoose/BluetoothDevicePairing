using BluetoothDevicePairing.Bluetooth.Adapters;
using BluetoothDevicePairing.Bluetooth.Devices;
using BluetoothDevicePairing.Utils;
using System.ComponentModel;
using Vanara.PInvoke;

namespace BluetoothDevicePairing.Commands.Utils;

internal static class AudioDeviceDisconnector
{
    public static void DisconnectBluetoothAudioDevice(Device device)
    {
        Console.WriteLine($"Request to disconnect Bluetooth device [{device}]");

        if (device.ConnectionStatus != ConnectionStatus.Connected)
        {
            throw new AppException($"The device '{device.Name}' is not connected");
        }

        var adapter = AdapterFinder.FindBluetoothAdapters().FirstOrDefault(a => a.MacAddress.RawAddress == device.Id.AdapterMac.RawAddress);
        if (adapter is null)
        {
            throw new AppException($"Couldn't find Bluetooth adapter '{device.Id.AdapterMac}'");
        }

        DisconnectDevice(adapter, device.Id.DeviceMac);
    }

    private static void DisconnectDevice(Adapter adapter, DeviceMacAddress deviceMac)
    {
        const uint IOCTL_BTH_DISCONNECT_DEVICE = 0x0041000C; // bthioctl.h: BTH_CTL(0x03), input: BTH_ADDR
        using var handle = Kernel32.CreateFile(adapter.Id, 0, FileShare.ReadWrite, null, FileMode.Open, 0, default);
        if (handle.IsInvalid)
        {
            var error = new Win32Exception();
            throw new AppException($"Couldn't open Bluetooth adapter '{adapter.MacAddress}': {error.Message} ({error.NativeErrorCode})");
        }

        if (!Kernel32.DeviceIoControl(handle, IOCTL_BTH_DISCONNECT_DEVICE, deviceMac.RawAddress))
        {
            var error = new Win32Exception();
            throw new AppException($"Couldn't disconnect device '{deviceMac}': {error.Message} ({error.NativeErrorCode})");
        }
    }
}
