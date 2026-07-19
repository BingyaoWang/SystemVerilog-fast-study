module tb;
  logic clk=0,rst_n=1,d=0,q;
  dff u(clk,rst_n,d,q);
  always #5 clk=~clk;
  initial begin
    $dumpfile("wave.vcd");
    $dumpvars(0, tb);
    #1; rst_n=0; #1; if(q!==0) $fatal(1, "reset failed");
    rst_n=1; d=1; @(posedge clk); #1;
    if(q!==1) $fatal(1, "capture 1 failed");
    d=0; @(posedge clk); #1;
    if(q!==0) $fatal(1, "capture 0 failed");
    $display("SVSPRINT_PASS dff");
    $finish;
  end
endmodule
