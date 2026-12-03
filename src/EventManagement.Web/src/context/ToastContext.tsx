import { createContext, useCallback, useContext, useMemo, useState, type ReactNode } from 'react';
interface Toast { id:number; message:string; kind:'error'|'success' }
interface ToastValue { notify:(message:string,kind?:'error'|'success')=>void }
const ToastContext=createContext<ToastValue|null>(null);
export function ToastProvider({children}:{children:ReactNode}) { const [items,setItems]=useState<Toast[]>([]); const notify=useCallback((message:string,kind:'error'|'success'='error')=>{const id=Date.now()+Math.random();setItems(x=>[...x,{id,message,kind}]);window.setTimeout(()=>setItems(x=>x.filter(t=>t.id!==id)),4500);},[]); const value=useMemo(()=>({notify}),[notify]); return <ToastContext.Provider value={value}>{children}<div className="toast-stack" aria-live="polite">{items.map(t=><div className={`toast ${t.kind}`} role="status" key={t.id}>{t.message}<button aria-label="Dismiss notification" onClick={()=>setItems(x=>x.filter(i=>i.id!==t.id))}>×</button></div>)}</div></ToastContext.Provider>; }
export function useToast(){const context=useContext(ToastContext);if(!context)throw new Error('useToast must be within ToastProvider');return context;}
