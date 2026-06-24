import re

with open('/Users/asimsinanyuksel/Desktop/Didem/manuscript_revised.md', 'r') as f:
    text = f.read()

# Find all citations in text (ignoring the References section)
ref_section_idx = text.rfind('**References**')
if ref_section_idx == -1:
    ref_section_idx = len(text)

main_text = text[:ref_section_idx]
ref_text = text[ref_section_idx:]

citations = []
for match in re.finditer(r'\[([\d,\s\-]+)\]', main_text):
    cite_str = match.group(1)
    # Split by comma
    parts = cite_str.split(',')
    for part in parts:
        part = part.strip()
        if '-' in part:
            start, end = part.split('-')
            citations.extend(list(range(int(start), int(end)+1)))
        else:
            try:
                citations.append(int(part))
            except:
                pass

citations = sorted(list(set(citations)))
print("Cited in text:", citations)

# Find all defined references
defined_refs = []
for match in re.finditer(r'^\[(\d+)\]', ref_text, re.MULTILINE):
    defined_refs.append(int(match.group(1)))

defined_refs = sorted(list(set(defined_refs)))
print("Defined references:", defined_refs)

missing_in_text = [r for r in defined_refs if r not in citations]
missing_in_refs = [c for c in citations if c not in defined_refs]

print("Defined but NOT cited:", missing_in_text)
print("Cited but NOT defined:", missing_in_refs)

