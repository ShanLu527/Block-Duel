Dialog = {}
local captured = {}
function Dialog.label(self, a) captured[#captured+1] = a.text return self end
function Dialog.button(self, a) captured[#captured+1] = a.text return self end
function Dialog.check(self, a) captured[#captured+1] = a.text return self end
function Dialog.separator(self, a) captured[#captured+1] = a.text or "" return self end

local zh = dofile("zh_i.lua")
io.write("translate('Web tools') = ", zh.translate("Web tools"), "\n")
io.write("translate('Some unknown English sentence about Settings') = ", zh.translate("Some unknown English sentence about Settings"), "\n")
io.write("translate('This tool Settings the Canvas Size') = ", zh.translate("This tool Settings the Canvas Size"), "\n")
io.write("translate('Settings') = ", zh.translate("Settings"), "\n")
io.write("install applied = ", tostring(Dialog.label ~= nil), "\n")

local d = {}
Dialog.label(d, { text = "This tool Settings the Canvas Size" })
io.write("installed label -> ", captured[1], "\n")
