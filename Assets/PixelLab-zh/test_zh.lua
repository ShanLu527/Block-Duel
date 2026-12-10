Dialog = {}
local captured = {}
function Dialog.label(self, a) captured[#captured+1] = a.text return self end
function Dialog.button(self, a) captured[#captured+1] = a.text return self end
function Dialog.check(self, a) captured[#captured+1] = a.text return self end
function Dialog.separator(self, a) captured[#captured+1] = a.text or "" return self end

dofile("zh_t.lua")

local d = {}
Dialog.label(d, { text = "Create image (Pro)" })
Dialog.button(d, { text = "Cancel" })
Dialog.label(d, { text = "Pro tools (Recommended)" })
Dialog.label(d, { text = "Must have an active canvas" })
Dialog.label(d, { text = "Non-square sizes (%dx%d) are experimental and may produce unexpected results." })
Dialog.label(d, { text = "Sizes above 128x128 are in beta and may produce unexpected results." })
Dialog.check(d, { text = "Always open" })
Dialog.separator(d, { text = "Web tools" })
Dialog.label(d, { text = "Some unknown English sentence about Settings" })
Dialog.label(d, { text = "Edit skeleton (ctrl+space+e)" })

for i, v in ipairs(captured) do io.write(i, ": ", v, "\n") end
