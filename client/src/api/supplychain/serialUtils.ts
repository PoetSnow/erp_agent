/** 从文本框解析序列号（支持换行、逗号、分号分隔） */
export function parseSerialNos(text: string): string[] {
  return text
    .split(/[\r\n,;，；\s]+/)
    .map((s) => s.trim())
    .filter(Boolean);
}

/** 校验序列号数量与数量是否一致；非管 SN 产品禁止录入 */
export function validateSerialQty(qty: number, serialNos: string[], isSerialManaged = true): string | null {
  if (!isSerialManaged) {
    if (serialNos.length > 0) {
      return "该产品无需录入序列号";
    }
    return null;
  }

  const expected = Math.round(Number(qty));
  if (serialNos.length !== expected) {
    return `序列号数量(${serialNos.length})须与数量(${expected})一致`;
  }
  const dup = serialNos.find((s, i) => serialNos.indexOf(s) !== i);
  if (dup) {
    return `序列号重复：${dup}`;
  }
  return null;
}
