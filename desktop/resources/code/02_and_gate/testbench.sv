module tb;
  logic a,b,y;
  integer i;
  dut u(a,b,y);
  initial begin
    $dumpfile("wave.vcd");
    $dumpvars(0, tb);
    for(i=0;i<4;i=i+1) begin
      {a,b}=i; #1;
      if(y !== (a & b)) $fatal(1, "case %0d failed", i);
    end
    $display("SVSPRINT_PASS and_gate");
    $finish;
  end
endmodule
