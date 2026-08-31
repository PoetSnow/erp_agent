/** 出库明细行：用于 BOM 列合并（同套装合并，产品行不合并） */
export interface OutboundPackLine {
  salesOrderKitId?: number;
  salesKitBomCode?: string;
  salesKitBomName?: string;
  kitQty?: number;
  productCode?: string;
  productName?: string;
  lineNo?: number;
}

/** 按套装分组排序，便于 BOM 列 rowspan */
export function sortOutboundPackLines<T extends OutboundPackLine>(lines: T[]): T[] {
  return [...lines].sort((a, b) => {
    const ka = a.salesOrderKitId ?? Number.MAX_SAFE_INTEGER;
    const kb = b.salesOrderKitId ?? Number.MAX_SAFE_INTEGER;
    if (ka !== kb) return ka - kb;
    return (a.lineNo ?? 0) - (b.lineNo ?? 0);
  });
}

/** 计算 BOM 列每行 rowspan，0 表示被合并隐藏 */
export function computeBomColumnSpans(lines: OutboundPackLine[]): number[] {
  const spans = new Array<number>(lines.length).fill(1);
  let i = 0;
  while (i < lines.length) {
    const kitId = lines[i].salesOrderKitId;
    if (!kitId) {
      spans[i] = 1;
      i += 1;
      continue;
    }
    let j = i + 1;
    while (j < lines.length && lines[j].salesOrderKitId === kitId) {
      j += 1;
    }
    spans[i] = j - i;
    for (let k = i + 1; k < j; k++) {
      spans[k] = 0;
    }
    i = j;
  }
  return spans;
}

export function formatBomCell(line: OutboundPackLine): string {
  if (!line.salesKitBomName && !line.salesKitBomCode) {
    return "—";
  }
  const parts: string[] = [];
  if (line.salesKitBomName) parts.push(line.salesKitBomName);
  if (line.salesKitBomCode) parts.push(`(${line.salesKitBomCode})`);
  if (line.kitQty && line.kitQty > 0) parts.push(`× ${line.kitQty} 套`);
  return parts.join("\n");
}

export function createBomSpanMethod(spans: number[]) {
  return ({ columnIndex, rowIndex }: { columnIndex: number; rowIndex: number }) => {
    if (columnIndex !== 0) return [1, 1];
    const span = spans[rowIndex] ?? 1;
    return span === 0 ? [0, 0] : [span, 1];
  };
}
